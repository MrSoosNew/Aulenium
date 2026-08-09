using Core.Render.Data.Textures;

namespace Core.Render.Graph
{
    public class GraphContext(IRender renderer, Dictionary<TextureHandle, ITexture> physicalTextures)
    {
        public IRender Renderer { get; } = renderer;

        public ITexture GetTexture(TextureHandle handle)
        {
            if (physicalTextures.TryGetValue(handle, out var texture))
                return texture;

            throw new KeyNotFoundException($"Ресурс с Handle {handle.Id} не найден в текущем кадре графа");
        }
    }
}