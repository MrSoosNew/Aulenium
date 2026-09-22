using Core.Render;
using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;

namespace Engine.Render.Graph
{
    public class RenderGraph(IRender renderer) : IRenderGraph
    {
        private readonly TexturePool texturePool = new(renderer.FactoryContext.Textures);
        private readonly List<IGraphPass> passes = [];

        private readonly Dictionary<string, TextureHandle> namedResourceHandles = [];
        private readonly Dictionary<TextureHandle, ITexture> physicalResources = [];
        private readonly Dictionary<TextureHandle, TextureDescription?> resourceDescriptions = [];
        private readonly Dictionary<TextureHandle, ResourceLifetime> resourceLifetimes = [];
        private readonly HashSet<TextureHandle> externalHandles = [];

        private readonly List<GraphNode> compiledNodes = [];

        private bool isDirty = true;
        private int nextHandleId = 0;

        public void AddPass(IGraphPass pass)
        {
            ArgumentNullException.ThrowIfNull(pass);

            if (passes.Any(p => p.Name == pass.Name))
                throw new InvalidOperationException($"Пасс с именем '{pass.Name}' уже добавлен в граф");

            if (!passes.Contains(pass))
            {
                passes.Add(pass);
                isDirty = true;
            }
        }

        public void RemovePass(string passName)
        {
            int removedCount = passes.RemoveAll(p => p.Name == passName);
            if (removedCount > 0)
                isDirty = true;
        }

        public void Execute(FrameStorage frameStorage)
        {
            CompileGraphIfNeeded();

            var context = new GraphContext(renderer, physicalResources);

            for (int i = 0; i < compiledNodes.Count; i++)
            {
                var node = compiledNodes[i];

                AllocateTexturesForPass(i);
                PrepareResourcesForPass(i);

                try
                {
                    node.Pass.Execute(context, frameStorage);
                }
                finally
                {
                    renderer.ResetRenderStates();
                    ReleaseTexturesForPass(i);
                }
            }
        }

        public void Resize()
        {
            texturePool.Clear();

            isDirty = true;
        }

        public TextureHandle GetTransientTexture(string name)
        {
            if (namedResourceHandles.TryGetValue(name, out var handle))
                return handle;

            return CreateHandle(name);
        }

        public TextureHandle GetExternalTexture(string name)
        {
            if (!namedResourceHandles.TryGetValue(name, out var handle))
                throw new InvalidOperationException($"External resource '{name}' не зарегистрирован");

            if (!externalHandles.Contains(handle))
                throw new InvalidOperationException($"Ресурс '{name}' зарегистрирован не как external");

            return handle;
        }

        public TextureHandle CreateTransientTexture(string name, in TextureDescription description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя ресурса не может быть пустым", nameof(name));

            if (namedResourceHandles.TryGetValue(name, out var handle))
            {
                if (externalHandles.Contains(handle))
                    throw new InvalidOperationException($"Ресурс '{name}' уже зарегистрирован как external");

                if (resourceDescriptions.TryGetValue(handle, out var existing) && existing.HasValue && !existing.Value.Equals(description))
                    throw new InvalidOperationException($"Ресурс '{name}' запрошен с разными описаниями");

                resourceDescriptions[handle] = description;

                return handle;
            }

            return CreateHandle(name, description);
        }

        public TextureHandle ImportExternalTexture(string name, ITexture externalTexture)
        {
            ArgumentNullException.ThrowIfNull(externalTexture);

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя ресурса не может быть пустым", nameof(name));

            if (namedResourceHandles.TryGetValue(name, out var existingHandle))
            {
                if (!externalHandles.Contains(existingHandle))
                    throw new InvalidOperationException($"Ресурс '{name}' уже зарегистрирован как transient");

                physicalResources[existingHandle] = externalTexture;
                resourceDescriptions[existingHandle] = externalTexture.Description;

                return existingHandle;
            }

            return CreateHandle(name, externalTexture.Description, external: true, physicalResource: externalTexture);
        }

        public void Dispose()
        {
            texturePool?.Dispose();

            foreach (var pass in passes)
            {
                if (pass is IDisposable disposablePass)
                    disposablePass.Dispose();
            }

            passes.Clear();

            ResetGraphState();
        }

        private void CompileGraphIfNeeded()
        {
            if (isDirty)
            {
                Compile();
                isDirty = false;
            }
        }

        private void Compile()
        {
            ResetGraphState();
            RegisterSystemResources();

            var rawNodes = new List<GraphNode>();

            foreach (var pass in passes)
            {
                var node = new GraphNode(pass);
                var builder = new RenderGraphBuilder(this, node);

                pass.Setup(builder);

                rawNodes.Add(node);
            }

            ValidateResourceDescriptions();

            var sortedNodes = RenderGraphSorter.Sort(rawNodes);
            compiledNodes.AddRange(sortedNodes);

            CullUnusedNodes();
            CalculateResourceLifetimes();
        }

        private void RegisterSystemResources()
        {
            ImportExternalTexture(RenderGraphResources.MainTarget, renderer.FrameContext.MainTarget);
            ImportExternalTexture(RenderGraphResources.DepthTarget, renderer.FrameContext.DepthTarget);
        }

        private void ValidateResourceDescriptions()
        {
            foreach (var (handle, description) in resourceDescriptions)
            {
                if (externalHandles.Contains(handle))
                    continue;

                if (!description.HasValue)
                    throw new InvalidOperationException($"Transient resource '{handle}' не имеет описания");
            }
        }

        private TextureHandle CreateHandle(string name, TextureDescription? description = null, bool external = false, ITexture? physicalResource = null)
        {
            var handle = new TextureHandle(nextHandleId++);

            namedResourceHandles[name] = handle;
            resourceDescriptions[handle] = description;

            if (external)
                externalHandles.Add(handle);

            if (physicalResource != null)
                physicalResources[handle] = physicalResource;

            return handle;
        }

        private void CullUnusedNodes()
        {
            var requiredResources = new HashSet<TextureHandle>();

            foreach (var handle in externalHandles)
                requiredResources.Add(handle);

            var activeNodes = new List<GraphNode>();

            for (int i = compiledNodes.Count - 1; i >= 0; i--)
            {
                var node = compiledNodes[i];

                bool isRequired = node.HasSideEffects || node.Writes.Any(w => requiredResources.Contains(w));

                if (isRequired)
                {
                    activeNodes.Add(node);

                    foreach (var readHandle in node.Reads)
                        requiredResources.Add(readHandle);
                }
            }

            activeNodes.Reverse();

            compiledNodes.Clear();
            compiledNodes.AddRange(activeNodes);
        }

        private void CalculateResourceLifetimes()
        {
            var firstPassMap = new Dictionary<TextureHandle, int>();
            var lastPassMap = new Dictionary<TextureHandle, int>();
            var firstWriteMap = new Dictionary<TextureHandle, int>();

            for (int passIndex = 0; passIndex < compiledNodes.Count; passIndex++)
            {
                var node = compiledNodes[passIndex];

                foreach (var handle in node.Reads.Concat(node.Writes))
                {
                    if (!firstPassMap.ContainsKey(handle))
                        firstPassMap[handle] = passIndex;

                    lastPassMap[handle] = passIndex;
                }

                foreach (var handle in node.Writes)
                {
                    if (!firstWriteMap.ContainsKey(handle))
                        firstWriteMap[handle] = passIndex;
                }
            }

            foreach (var handle in firstPassMap.Keys)
            {
                int firstWriteValue = firstWriteMap.TryGetValue(handle, out var firstWrite) ? firstWrite : -1;

                resourceLifetimes[handle] = new ResourceLifetime(firstPassMap[handle], lastPassMap[handle], firstWriteValue);
            }
        }


        private void AllocateTexturesForPass(int passIndex)
        {
            var frameContext = renderer.FrameContext;

            foreach (var (handle, lifetime) in resourceLifetimes)
            {
                if (lifetime.FirstPass != passIndex || externalHandles.Contains(handle))
                    continue;

                var description = GetResourceDescription(handle);
                var concreteDescription = description.Resolve(frameContext.Width, frameContext.Height);

                physicalResources[handle] = texturePool.Get(concreteDescription);
            }
        }

        private void PrepareResourcesForPass(int passIndex)
        {
            foreach (var (handle, lifetime) in resourceLifetimes)
            {
                if (lifetime.FirstWritePass != passIndex)
                    continue;

                if (!physicalResources.TryGetValue(handle, out var texture))
                    continue;

                var description = GetResourceDescription(handle);

                ClearResourceIfRequired(texture, description);
            }
        }

        private TextureDescription GetResourceDescription(TextureHandle handle)
        {
            if (!resourceDescriptions.TryGetValue(handle, out var description) || !description.HasValue)
                throw new InvalidOperationException($"Transient resource '{handle.Id}' не имеет описания");

            return description.Value;
        }

        private void ReleaseTexturesForPass(int passIndex)
        {
            foreach (var (handle, lifetime) in resourceLifetimes)
            {
                if (lifetime.LastPass != passIndex)
                    continue;

                if (externalHandles.Contains(handle))
                    continue;

                if (physicalResources.Remove(handle, out var texture))
                    texturePool.Release(texture);
            }
        }

        private void ClearResourceIfRequired(ITexture texture, TextureDescription description)
        {
            var clearValue = description.ClearValue;

            switch (clearValue.Mode)
            {
                case TextureClearMode.Disable:
                    return;
                case TextureClearMode.Color:
                    renderer.ClearColorTargetSlice(texture, clearValue.Slice, clearValue.Color);
                    return;
                case TextureClearMode.Depth:
                    renderer.ClearDepthTargetSlice(texture, clearValue.Slice, clearValue.Depth);
                    return;
            }
        }

        private void ResetGraphState()
        {
            nextHandleId = 0;
            namedResourceHandles.Clear();
            resourceDescriptions.Clear();
            physicalResources.Clear();
            externalHandles.Clear();
            resourceLifetimes.Clear();
            compiledNodes.Clear();
        }
    }
}