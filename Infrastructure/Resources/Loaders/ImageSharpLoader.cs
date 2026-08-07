using Core.Resources.Data.Textures;
using Core.Resources.Loaders;
using Infrastructure.Resources.Adapters;
using SixLabors.ImageSharp;

namespace Infrastructure.Resources.Loaders
{
    public class ImageSharpLoader : IImageLoader
    {
        public TextureData LoadImage(string path, TextureFormat targetFormat)
        {
            using var image = Image.Load(path);
            byte[] pixels = ImageSharpAdapter.ConvertToEngineFormat(image, targetFormat);

            return new TextureData
            {
                Pixels = pixels,
                Width = image.Width,
                Height = image.Height
            };
        }
    }
}