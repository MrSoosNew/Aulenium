using Core.Resources.Data.Textures;

namespace Core.Resources.Loaders
{
    public interface IImageLoader
    {
        public TextureData LoadImage(string path, TextureFormat targetFormat);
    }
}