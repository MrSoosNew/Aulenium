using Core.Render.Data.Textures;
using Core.Resources.Data.Textures;
using Infrastructure.Render.DirectX11.Data.Textures.Processors;
using Math.Color;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Textures
{
    public class D3D11TextureFactory(ID3D11Device device) : ITextureFactory
    {
        public ITexture CreateTexture(in TextureDescription desc, byte[] initialPixels = null)
        {
            if (desc.Size.Width <= 0 || desc.Size.Height <= 0)
                throw new ArgumentException($"Размеры текстуры должны быть больше нуля ({desc.Size.Width}x{desc.Size.Height})");

            return desc.Dimension switch
            {
                TextureDimension.Texture1D => D3D11Texture1DProcessor.Create(device, desc, initialPixels),
                TextureDimension.Texture2D => D3D11Texture2DProcessor.Create(device, desc, initialPixels),
                TextureDimension.Texture2DArray => D3D11Texture2DArrayProcessor.Create(device, desc, initialPixels),
                TextureDimension.TextureCube => D3D11TextureCubeProcessor.Create(device, desc, initialPixels),
                TextureDimension.Texture3D => D3D11Texture3DProcessor.Create(device, desc, initialPixels),
                TextureDimension.TextureCubeArray => D3D11TextureCubeArrayProcessor.Create(device, desc, initialPixels),
                _ => throw new NotSupportedException($"Dimension {desc.Dimension} пока не поддерживается фабрикой")
            };
        }

        public ITexture CreateSolidColorTexture(Color32 color)
        {
            var sizeDescription = TextureSize.Absolute(1, 1);

            var desc = new TextureDescription(
                sizeDescription, 1, 1,
                TextureClear.None,
                TextureFormat.Rgba32,
                TextureDimension.Texture2D,
                TextureBindFlags.ShaderResource, 1);

            return CreateTexture(desc, color.ToArray());
        }
    }
}