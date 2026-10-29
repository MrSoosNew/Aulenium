using Core.Render.Textures;
using Vortice.Direct3D11;

namespace Platform.Render.DirectX11.Textures
{
    public class D3D11Texture : ITexture
    {
        private readonly ID3D11Resource resource;
        private readonly TextureDescription description;
        private readonly ID3D11RenderTargetView[] rtvs;
        private readonly ID3D11DepthStencilView[] dsvs;
        private readonly ID3D11ShaderResourceView srv;

        public ID3D11Resource Resource => resource;
        public TextureDescription Description => description;
        public ID3D11ShaderResourceView? ShaderResourceView => srv;
        public ID3D11RenderTargetView[]? RenderTargetViews => rtvs;
        public ID3D11DepthStencilView[]? DepthStencilViews => dsvs;

        public int Width => Description.Size.Width;
        public int Height => Description.Size.Height;

        public D3D11Texture(
            in TextureDescription description,
            ID3D11Resource resource,
            ID3D11ShaderResourceView srv = null,
            ID3D11RenderTargetView[] rtvs = null,
            ID3D11DepthStencilView[] dsvs = null)
        {
            this.resource = resource;
            this.description = description;
            this.srv = srv;
            this.rtvs = rtvs ?? [];
            this.dsvs = dsvs ?? [];
        }

        public ID3D11RenderTargetView? GetRenderTargetViewSlice(int slice = 0)
        {
            if (slice < 0 || slice >= rtvs.Length)
                return null;

            return rtvs[slice];
        }

        public ID3D11DepthStencilView? GetDepthStencilViewSlice(int slice = 0)
        {
            if (slice < 0 || slice >= dsvs.Length)
                return null;

            return dsvs[slice];
        }

        public void Dispose()
        {
            srv?.Dispose();

            foreach (var rtv in rtvs)
                rtv?.Dispose();

            foreach (var dsv in dsvs)
                dsv?.Dispose();

            Resource?.Dispose();
        }
    }
}