using Core.Render.Data.Textures;

namespace Core.Render.Graph
{
    public class GraphContext
    {
        private readonly Dictionary<TextureHandle, ITarget> physicalTargets;

        public IRender Renderer { get; }

        public GraphContext(IRender renderer, Dictionary<TextureHandle, ITarget> physicalTargets)
        {
            Renderer = renderer;
            this.physicalTargets = physicalTargets;
        }

        public ITarget GetTarget(TextureHandle handle)
        {
            if (physicalTargets.TryGetValue(handle, out var target))
                return target;

            throw new KeyNotFoundException($"Ресурс с Handle {handle.Id} не найден в текущем кадре графа");
        }

        public ITexture GetTexture(TextureHandle handle)
        {
            var target = GetTarget(handle);
            if (target is ITexture texture)
                return texture;

            throw new InvalidCastException($"Target {handle.Id} не реализует IRenderTexture");
        }
    }
}