using Core.Render.Data.Textures;
using Core.Resources.Data.Textures;
using Infrastructure.Render.DirectX11.Data.Textures.Creators;
using Math.Color;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Textures
{
    public class D3D11TextureFactory : ITextureFactory
    {
        private readonly ID3D11Device device;

        public D3D11TextureFactory(ID3D11Device device)
        {
            this.device = device ?? throw new ArgumentNullException(nameof(device));
        }

        public ITexture CreateTexture(in TextureDescription desc, byte[] initialPixels = null)
        {
            if (desc.Width <= 0 || desc.Height <= 0)
                throw new ArgumentException($"Размеры текстуры должны быть больше нуля ({desc.Width}x{desc.Height})");

            return desc.Dimension switch
            {
                TextureDimension.Texture1D => D3D11Texture1DCreator.Create(device, desc, initialPixels),
                TextureDimension.Texture2D => D3D11Texture2DCreator.Create(device, desc, initialPixels),
                TextureDimension.Texture2DArray => D3D11Texture2DArrayCreator.Create(device, desc, initialPixels),
                TextureDimension.TextureCube => D3D11TextureCubeCreator.Create(device, desc, initialPixels),
                TextureDimension.Texture3D => D3D11Texture3DCreator.Create(device, desc, initialPixels),
                _ => throw new NotSupportedException($"Dimension {desc.Dimension} пока не поддерживается фабрикой.")
            };
        }

        public ITexture CreateSolidColorTexture(Color32 color)
        {
            var desc = TextureDescription.Absolute(
                1, 1, 1,
                TextureClearValue.None,
                TextureFormat.Rgba32,
                TextureBindFlags.ShaderResource,
                TextureDimension.Texture2D, 1);

            return CreateTexture(desc, color.ToArray());
        }
    }
}