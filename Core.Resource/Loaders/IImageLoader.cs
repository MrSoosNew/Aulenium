using Core.Resource.Textures;

namespace Core.Resource.Loaders
{
    public interface IImageLoader
    {
        public TextureData LoadImage(string path, TextureFormat targetFormat);
    }
}