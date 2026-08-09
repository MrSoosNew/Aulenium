using Core.Render.Data.Textures;
using Math.Color;
using Vortice.Direct3D11;
using Vortice.Mathematics;

namespace Infrastructure.Render.DirectX11.Data.Textures
{
    public class D3D11TextureService
    {
        private const int MaxRenderTargets = 8;

        private readonly ID3D11DeviceContext context;
        private readonly ID3D11RenderTargetView[] pendingRTVs = new ID3D11RenderTargetView[MaxRenderTargets];
        private readonly ID3D11RenderTargetView[] activeRTVs = new ID3D11RenderTargetView[MaxRenderTargets];

        private int activeRTVCount;
        private ID3D11DepthStencilView activeDSV;

        public ITexture CurrentTarget { get; private set; }

        public D3D11TextureService(ID3D11DeviceContext context)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void SetColorAndDepthTarget(
            ITexture target,
            ITexture depthTarget)
        {
            ValidateTarget(target);
            ValidateDepthTarget(depthTarget);

            var rtv = GetRenderTargetView(target);
            var dsv = GetDepthStencilView(depthTarget);

            if (IsSameSingleTargetState(rtv, dsv))
            {
                CurrentTarget = target;
                return;
            }

            ClearActiveRenderTargets();

            activeRTVs[0] = rtv;
            activeRTVCount = 1;
            activeDSV = dsv;
            CurrentTarget = target;

            context.OMSetRenderTargets(1, activeRTVs, activeDSV);
        }

        public void SetColorTargetOnly(ITexture target)
        {
            ValidateTarget(target);

            var rtv = GetRenderTargetView(target);

            if (IsSameSingleTargetState(rtv, null))
            {
                CurrentTarget = target;
                return;
            }

            ClearActiveRenderTargets();

            activeRTVs[0] = rtv;
            activeRTVCount = 1;
            activeDSV = null;
            CurrentTarget = target;

            context.OMSetRenderTargets(1, activeRTVs, null);
        }

        public void SetDepthTargetOnly(ITexture depthTarget)
        {
            ValidateDepthTarget(depthTarget);

            var dsv = GetDepthStencilView(depthTarget);

            if (IsSameDepthOnlyState(dsv))
            {
                CurrentTarget = null;
                return;
            }

            ClearActiveRenderTargets();

            activeRTVCount = 0;
            activeDSV = dsv;
            CurrentTarget = null;

            context.OMSetRenderTargets(0, activeRTVs, activeDSV);
        }

        public void SetColorsAndDepthTargets(ITexture[] colorTargets, ITexture depthTarget)
        {
            ValidateRenderTargets(colorTargets);
            ValidateDepthTarget(depthTarget);

            var dsv = GetDepthStencilView(depthTarget);

            CacheRenderTargetViews(colorTargets);

            if (!IsSameMultiTargetState(colorTargets.Length, dsv))
                ApplyMultiTargetState(colorTargets.Length, dsv);

            CurrentTarget = GetPrimaryTarget(colorTargets);

            ClearRenderTargetCache(colorTargets.Length);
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

            context.ClearRenderTargetView(dxTarget.RenderTargetView, FromColorHDR(color));
        }

        public void ClearRenderTargets(ITexture[] targets, ColorHDR color)
        {
            if (targets == null || targets.Length == 0)
                return;

            var color4 = FromColorHDR(color);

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
            ClearActiveRenderTargets();
            ClearRenderTargetCache(MaxRenderTargets);

            activeRTVCount = 0;
            activeDSV = null;
            CurrentTarget = null;
        }

        private static void ValidateTarget(ITexture target)
        {
            ArgumentNullException.ThrowIfNull(target);

            if (target is not D3D11Texture)
                throw new ArgumentException("Render target должен быть D3D11Texture", nameof(target));

            if (GetRenderTargetView(target) == null)
                throw new ArgumentException("Render target не содержит RenderTargetView", nameof(target));
        }

        private static void ValidateDepthTarget(ITexture depthTarget)
        {
            ArgumentNullException.ThrowIfNull(depthTarget);

            if (depthTarget is not D3D11Texture)
                throw new ArgumentException("Depth target должен быть D3D11Texture", nameof(depthTarget));

            if (GetDepthStencilView(depthTarget) == null)
                throw new ArgumentException("Depth target не содержит DepthStencilView", nameof(depthTarget));
        }

        private static void ValidateRenderTargets(ITexture[] colorTargets)
        {
            ArgumentNullException.ThrowIfNull(colorTargets);

            if (colorTargets.Length == 0)
                throw new ArgumentException("Необходимо указать хотя бы один render target", nameof(colorTargets));

            if (colorTargets.Length > MaxRenderTargets)
                throw new ArgumentOutOfRangeException(nameof(colorTargets), $"Количество render targets не может превышать {MaxRenderTargets}");

            foreach (var target in colorTargets)
                ValidateTarget(target);
        }

        private void CacheRenderTargetViews(ITexture[] colorTargets)
        {
            for (int i = 0; i < colorTargets.Length; i++)
                pendingRTVs[i] = GetRenderTargetView(colorTargets[i]);
        }

        private bool IsSameSingleTargetState(ID3D11RenderTargetView rtv, ID3D11DepthStencilView dsv)
        {
            var expectedRTVCount = rtv != null ? 1 : 0;

            if (activeRTVCount != expectedRTVCount)
                return false;

            if (activeDSV != dsv)
                return false;

            if (rtv != null && activeRTVs[0] != rtv)
                return false;

            return true;
        }

        private bool IsSameDepthOnlyState(
            ID3D11DepthStencilView dsv)
        {
            if (activeRTVCount != 0)
                return false;

            return activeDSV == dsv;
        }

        private bool IsSameMultiTargetState(int targetCount, ID3D11DepthStencilView dsv)
        {
            if (activeRTVCount != targetCount)
                return false;

            if (activeDSV != dsv)
                return false;

            for (int i = 0; i < targetCount; i++)
            {
                if (activeRTVs[i] != pendingRTVs[i])
                    return false;
            }

            return true;
        }

        private void ApplyMultiTargetState(int targetCount, ID3D11DepthStencilView dsv)
        {
            ClearActiveRenderTargets();

            Array.Copy(pendingRTVs, activeRTVs, targetCount);

            activeRTVCount = targetCount;
            activeDSV = dsv;

            context.OMSetRenderTargets((uint)activeRTVCount, activeRTVs, activeDSV);
        }

        private void ClearActiveRenderTargets()
        {
            Array.Clear(activeRTVs, 0, MaxRenderTargets);
        }

        private void ClearRenderTargetCache(int count)
        {
            Array.Clear(pendingRTVs, 0, count);
        }

        private static ITexture GetPrimaryTarget(ITexture[] colorTargets)
        {
            return colorTargets.Length > 0 ? colorTargets[0] : null;
        }

        private static ID3D11RenderTargetView GetRenderTargetView(ITexture target)
        {
            return (target as D3D11Texture)?.RenderTargetView;
        }

        private static ID3D11DepthStencilView GetDepthStencilView(ITexture target)
        {
            return (target as D3D11Texture)?.DepthStencilView;
        }

        private static Color4 FromColorHDR(ColorHDR color)
        {
            return new Color4(color.R, color.G, color.B, color.A);
        }
    }
}