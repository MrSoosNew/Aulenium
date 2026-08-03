using Core.Resources.Data.Textures;
using Core.Resources.Loaders;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Infrastructure.Resources.Loaders
{
    public class ImageSharpLoader : IImageLoader
    {
        public TextureData LoadImage(string path)
        {
            using var image = Image.Load<Rgba32>(path);

            var pixelData = new byte[image.Width * image.Height * 4];
            image.CopyPixelDataTo(pixelData);

            return new TextureData
            {
                Pixels = pixelData,
                Width = image.Width,
                Height = image.Height,
                Format = TextureFormat.Rgba32
            };
        }
    }
}