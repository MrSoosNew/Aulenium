using Core.Resources.Data.Textures;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Runtime.InteropServices;

namespace Infrastructure.Resources.Adapters
{
    public static class ImageSharpAdapter
    {
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private readonly struct Half4
        {
            public readonly Half R;
            public readonly Half G;
            public readonly Half B;
            public readonly Half A;

            public Half4(Half r, Half g, Half b, Half a)
            {
                R = r; G = g; B = b; A = a;
            }
        }

        public static byte[] ConvertToEngineFormat(Image image, TextureFormat targetFormat)
        {
            image.Mutate(x => x.Flip(FlipMode.Vertical));
            image.Mutate(x => x.Flip(FlipMode.Horizontal));

            int width = image.Width;
            int height = image.Height;

            return targetFormat switch
            {
                TextureFormat.R8 => ConvertToL8(image, width, height),
                TextureFormat.Rgba32 => ConvertToRgba32(image, width, height),
                TextureFormat.Bgra32 => ConvertToBgra32(image, width, height),
                TextureFormat.Rgba16_Float => ConvertToRgba16Float(image, width, height),
                _ => throw new NotSupportedException($"[ImageSharpAdapter] Формат {targetFormat} не поддерживается для авто-конвертации из CPU изображения.")
            };
        }

        private static byte[] ConvertToL8(Image image, int width, int height)
        {
            using var img = image.CloneAs<L8>();
            var pixels = new byte[width * height];
            img.CopyPixelDataTo(pixels);

            return pixels;
        }

        private static byte[] ConvertToRgba32(Image image, int width, int height)
        {
            using var img = image.CloneAs<Rgba32>();
            var pixels = new byte[width * height * 4];
            img.CopyPixelDataTo(pixels);

            return pixels;
        }

        private static byte[] ConvertToBgra32(Image image, int width, int height)
        {
            using var img = image.CloneAs<Bgra32>();
            var pixels = new byte[width * height * 4];
            img.CopyPixelDataTo(pixels);

            return pixels;
        }

        private static byte[] ConvertToRgba16Float(Image image, int width, int height)
        {
            using var imgVector = image.CloneAs<RgbaVector>();
            var bytes = new byte[width * height * 8];

            imgVector.ProcessPixelRows(accessor =>
            {
                Span<Half4> halfPixels = MemoryMarshal.Cast<byte, Half4>(bytes.AsSpan());

                for (int y = 0; y < accessor.Height; y++)
                {
                    Span<RgbaVector> row = accessor.GetRowSpan(y);
                    int rowOffset = y * width;

                    for (int x = 0; x < row.Length; x++)
                    {
                        ref var pixel = ref row[x];
                        halfPixels[rowOffset + x] = new Half4(
                            (Half)pixel.R,
                            (Half)pixel.G,
                            (Half)pixel.B,
                            (Half)pixel.A
                        );
                    }
                }
            });

            return bytes;
        }
    }
}