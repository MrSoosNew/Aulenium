using Core.Render.Data.Textures;
using Core.Resources.Data.Textures;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Textures
{
    public class D3D11Target : ITarget, ITexture
    {
        public int Width { get; }
        public int Height { get; }
        public TextureFormat Format { get; }
        public ID3D11RenderTargetView RenderTargetView { get; }
        public ID3D11DepthStencilView DepthStencilView { get; }
        public ID3D11ShaderResourceView ShaderResourceView { get; }

        public D3D11Target(
            int width, int height, TextureFormat format,
            ID3D11RenderTargetView rtv = null,
            ID3D11DepthStencilView dsv = null,
            ID3D11ShaderResourceView srv = null)
        {
            Width = width;
            Height = height;
            Format = format;
            RenderTargetView = rtv;
            DepthStencilView = dsv;
            ShaderResourceView = srv;
        }

        public void Dispose()
        {
            RenderTargetView?.Dispose();
            DepthStencilView?.Dispose();
            ShaderResourceView?.Dispose();
        }
    }
}