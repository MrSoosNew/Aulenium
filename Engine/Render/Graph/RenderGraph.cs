using Core.Render;
using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;
using Math.Color;

namespace Engine.Render.Graph
{
    public class RenderGraph : IRenderGraph
    {
        private readonly IRender renderer;
        private readonly ITargetPool targetPool;
        private readonly List<IGraphPass> passes = new();

        private readonly Dictionary<string, TextureHandle> namedResourceHandles = new();
        private readonly Dictionary<TextureHandle, ITarget> physicalResources = new();
        private readonly Dictionary<TextureHandle, TargetDescription> transientDescriptions = new();
        private readonly HashSet<TextureHandle> externalHandles = new();

        private readonly List<GraphNode> compiledNodes = new();

        private bool isDirty = true;
        private int nextHandleId = 0;

        public RenderGraph(IRender renderer, ITargetPool targetPool)
        {
            this.renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
            this.targetPool = targetPool ?? throw new ArgumentNullException(nameof(targetPool));
        }

        public void AddPass(IGraphPass pass)
        {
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
            if (isDirty)
            {
                Compile();
                isDirty = false;
            }

            BindExternalFrameTargets();
            AllocateTransientTargets();

            var context = new GraphContext(renderer, physicalResources);

            foreach (var node in compiledNodes)
                node.Pass.Execute(context, frameStorage);

            ReleaseTransientTargets();
        }

        private void BindExternalFrameTargets()
        {
            var frameContext = renderer.FrameContext;

            if (namedResourceHandles.TryGetValue(RenderGraphResources.MainTarget, out var mainHandle))
            {
                physicalResources[mainHandle] = frameContext.MainTarget;
                externalHandles.Add(mainHandle);

                renderer.ClearRenderTarget(frameContext.MainTarget, ColorHDR.Black);
            }

            if (namedResourceHandles.TryGetValue(RenderGraphResources.DepthTarget, out var depthHandle))
            {
                physicalResources[depthHandle] = frameContext.DepthTarget;
                externalHandles.Add(depthHandle);
            }
        }

        public TextureHandle GetOrImportExternalTarget(string name, ITarget externalTarget)
        {
            var handle = GetOrCreateTransientTarget(name, default);
            if (externalTarget != null)
            {
                physicalResources[handle] = externalTarget;
                externalHandles.Add(handle);
            }

            return handle;
        }

        public TextureHandle GetOrCreateTransientTarget(string name, TargetDescription description)
        {
            if (namedResourceHandles.TryGetValue(name, out var handle))
            {
                if (!transientDescriptions[handle].Equals(description) && !description.Equals(default))
                    throw new InvalidOperationException($"Конфликт! Ресурс '{name}' запрошен с разными TargetDescription.");

                return handle;
            }

            handle = new TextureHandle(nextHandleId++);
            namedResourceHandles[name] = handle;
            transientDescriptions[handle] = description;

            return handle;
        }

        private void Compile()
        {
            namedResourceHandles.Clear();
            transientDescriptions.Clear();
            physicalResources.Clear();
            externalHandles.Clear();
            compiledNodes.Clear();
            nextHandleId = 0;

            var rawNodes = new List<GraphNode>();

            foreach (var pass in passes)
            {
                var node = new GraphNode(pass);
                var builder = new RenderGraphBuilder(this, node);
                pass.Setup(builder);
                rawNodes.Add(node);
            }

            var sortedNodes = RenderGraphSorter.Sort(rawNodes);
            compiledNodes.AddRange(sortedNodes);
        }

        private void AllocateTransientTargets()
        {
            var frameContext = renderer.FrameContext;

            foreach (var (handle, desc) in transientDescriptions)
            {
                if (!externalHandles.Contains(handle))
                    physicalResources[handle] = targetPool.Get(desc, frameContext.RenderWidth, frameContext.RenderHeight);
            }
        }

        private void ReleaseTransientTargets()
        {
            foreach (var (handle, desc) in transientDescriptions)
            {
                if (!externalHandles.Contains(handle))
                {
                    if (physicalResources.TryGetValue(handle, out var target))
                    {
                        targetPool.Release(target);
                        physicalResources.Remove(handle);
                    }
                }
            }
        }
    }
}