using Core.Render.Data.Textures;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Textures
{
    public class D3D11Texture : ITexture
    {
        public TextureDescription Description { get; }

        public ID3D11ShaderResourceView ShaderResourceView { get; }
        public ID3D11RenderTargetView RenderTargetView { get; }
        public ID3D11DepthStencilView DepthStencilView { get; }

        public D3D11Texture(
            in TextureDescription desc,
            ID3D11ShaderResourceView srv = null,
            ID3D11RenderTargetView rtv = null,
            ID3D11DepthStencilView dsv = null)
        {
            Description = desc;
            ShaderResourceView = srv;
            RenderTargetView = rtv;
            DepthStencilView = dsv;
        }

        public void Dispose()
        {
            ShaderResourceView?.Dispose();
            RenderTargetView?.Dispose();
            DepthStencilView?.Dispose();
        }
    }
}