using Core.Render.Data.Textures;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Textures
{
    public class D3D11Texture : ITexture
    {
        public int Width { get; }
        public int Height { get; }
        public ID3D11ShaderResourceView ShaderResourceView { get; }

        public D3D11Texture(int width, int height, ID3D11ShaderResourceView srv)
        {
            Width = width;
            Height = height;
            ShaderResourceView = srv;
        }

        public void Dispose()
        {
            ShaderResourceView?.Dispose();
        }
    }
}