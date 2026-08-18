using Core.Render.Data.Textures;

namespace Core.Render.Graph
{
    public readonly record struct GraphContext(IRender Renderer, Dictionary<TextureHandle, ITexture> PhysicalTextures)
    {
        public ITexture GetTexture(TextureHandle handle)
        {
            if (PhysicalTextures.TryGetValue(handle, out var texture))
                return texture;

            throw new KeyNotFoundException($"Ресурс с Handle {handle.Id} не найден в текущем контексте графа");
        }
    }
}