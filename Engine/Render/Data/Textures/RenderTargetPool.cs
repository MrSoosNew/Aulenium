using Core.Render.Data.Textures;
using Core.Render.Factories;

namespace Engine.Render.Data.Textures
{
    public class RenderTargetPool : ITargetPool
    {
        private readonly ITextureFactory textureFactory;
        private readonly Dictionary<PhysicalKey, Stack<ITarget>> pool = new();
        private readonly List<ITarget> allTargets = new();

        public RenderTargetPool(ITextureFactory textureFactory)
        {
            this.textureFactory = textureFactory ?? throw new ArgumentNullException(nameof(textureFactory));
        }

        public ITarget Get(TargetDescription description, int renderWidth, int renderHeight)
        {
            var size = description.GetRealSize(renderWidth, renderHeight);
            int width = (int)size.X;
            int height = (int)size.Y;

            var key = new PhysicalKey(width, height, description.Format, description.UseMipMaps);

            if (pool.TryGetValue(key, out var stack) && stack.Count > 0)
                return stack.Pop();

            var newTarget = textureFactory.CreateRenderTarget(width, height, description.Format);

            allTargets.Add(newTarget);

            return newTarget;
        }

        public void Release(ITarget target)
        {
            if (target == null)
                return;

            var key = new PhysicalKey(target.Width, target.Height, target.Format, false);

            if (!pool.TryGetValue(key, out var stack))
            {
                stack = new Stack<ITarget>();
                pool[key] = stack;
            }

            stack.Push(target);
        }

        public void Clear()
        {
            foreach (var target in allTargets)
                target.Dispose();

            allTargets.Clear();
            pool.Clear();
        }

        public void Dispose() => Clear();
    }
}