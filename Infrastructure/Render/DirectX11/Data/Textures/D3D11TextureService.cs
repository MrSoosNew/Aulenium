using Core.Render.Data.Textures;
using Math.Color;
using Vortice.Direct3D11;
using Vortice.Mathematics;

namespace Infrastructure.Render.DirectX11.Data.Textures
{
    public class D3D11TextureService
    {
        private readonly ID3D11DeviceContext context;
        private readonly ID3D11RenderTargetView[] gBufferViewsCache = new ID3D11RenderTargetView[8];

        private ID3D11RenderTargetView activeRTV;
        private ID3D11DepthStencilView activeDSV;

        public ITexture CurrentTarget { get; private set; }

        public D3D11TextureService(ID3D11DeviceContext context)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void SetRenderTarget(ITexture target, ITexture depthTarget = null)
        {
            var dxTarget = target as D3D11Texture;
            var rtv = dxTarget?.RenderTargetView;
            var dsv = depthTarget != null ? (depthTarget as D3D11Texture)?.DepthStencilView : null;

            if (rtv == null)
                return;

            if (activeRTV == rtv && activeDSV == dsv)
                return;

            activeRTV = rtv;
            activeDSV = dsv;
            CurrentTarget = dxTarget;

            context.OMSetRenderTargets(rtv, dsv);
        }

        public void SetRenderTargets(ITexture[] colorTargets, ITexture depthTarget)
        {
            if (colorTargets == null || colorTargets.Length == 0)
                return;

            for (int i = 0; i < colorTargets.Length; i++)
                gBufferViewsCache[i] = (colorTargets[i] as D3D11Texture)?.RenderTargetView;

            var dsv = (depthTarget as D3D11Texture)?.DepthStencilView;

            context.OMSetRenderTargets((uint)colorTargets.Length, gBufferViewsCache, dsv);

            Array.Clear(gBufferViewsCache, 0, colorTargets.Length);

            activeRTV = null;
            activeDSV = null;
        }

        public void SetViewport(int x, int y, int width, int height)
        {
            if (width <= 0 || height <= 0)
                return;

            context.RSSetViewport(x, y, width, height);
        }

        public void ClearRenderTarget(ITexture target, ColorHDR color)
        {
            var dxTarget = target as D3D11Texture;
            if (dxTarget?.RenderTargetView == null)
                return;

            context.ClearRenderTargetView(dxTarget.RenderTargetView, new Color4(color.R, color.G, color.B, color.A));
        }

        public void ClearRenderTargets(ITexture[] targets, ColorHDR color)
        {
            var color4 = new Color4(color.R, color.G, color.B, color.A);

            foreach (var target in targets)
            {
                if (target is D3D11Texture dxTarget && dxTarget.RenderTargetView != null)
                    context.ClearRenderTargetView(dxTarget.RenderTargetView, color4);
            }
        }

        public void ClearDepthBuffer(ITexture depthTarget, float depth = 1.0f)
        {
            var dxTarget = depthTarget as D3D11Texture;
            if (dxTarget?.DepthStencilView == null)
                return;

            context.ClearDepthStencilView(dxTarget.DepthStencilView, DepthStencilClearFlags.Depth, depth, 0);
        }

        public void ResetTracking()
        {
            activeRTV = null;
            activeDSV = null;
            CurrentTarget = null;
        }
    }
}