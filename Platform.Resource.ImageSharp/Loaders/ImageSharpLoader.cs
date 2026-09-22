using Core.Resource.Textures;
using Core.Resource.Loaders;
using SixLabors.ImageSharp;
using Platform.Resource.ImageSharp.Adapters;

namespace Platform.Resource.ImageSharp.Loaders
{
    public class ImageSharpLoader : IImageLoader
    {
        public TextureData LoadImage(string path, TextureFormat targetFormat)
        {
            using var image = Image.Load(path);
            byte[] pixels = ImageSharpAdapter.ConvertToEngineFormat(image, targetFormat);

            return new TextureData(pixels, image.Width, image.Height);
        }
    }
}