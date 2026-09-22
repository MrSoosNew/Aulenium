using Core.Math.Color;

namespace Core.Render.Textures
{
    public interface ITextureFactory
    {
        ITexture CreateTexture(in TextureDescription desc, byte[] initialPixels = null);
        ITexture CreateSolidColorTexture(Color32 color);
    }
}