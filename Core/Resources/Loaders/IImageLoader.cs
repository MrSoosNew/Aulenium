using Core.Resources.Data.Textures;

namespace Core.Resources.Loaders
{
    public interface IImageLoader
    {
        TextureData LoadImage(string path);
    }
}