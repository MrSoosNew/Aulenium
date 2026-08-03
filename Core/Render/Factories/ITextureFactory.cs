using Core.Render.Data.Textures;
using Core.Resources.Data.Textures;
using Math.Color;

namespace Core.Render.Factories
{
    public interface ITextureFactory
    {
        ITexture CreateTexture(TextureData data);
        ITexture CreateSolidColorTexture(Color32 color);
        ITarget CreateRenderTarget(int width, int height, TextureFormat format);
        ITarget CreateDepthTarget(int width, int height, TextureFormat format = TextureFormat.Depth24Stencil8);
    }
}