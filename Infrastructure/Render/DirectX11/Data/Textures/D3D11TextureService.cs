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
        private ID3D11DepthStencilView? activeDSV;

        public D3D11Texture? CurrentTarget { get; private set; }

        public D3D11TextureService(ID3D11DeviceContext context)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void SetColorAndDepthTarget(D3D11Texture colorTarget, D3D11Texture depthTarget)
        {
            SetColorAndDepthTargetSlice(colorTarget, 0, depthTarget, 0);
        }

        public void SetColorAndDepthTargetSlice(D3D11Texture colorTarget, int colorSlice, D3D11Texture depthTarget, int depthSlice)
        {
            var rtv = GetRequiredRTV(colorTarget, colorSlice, nameof(colorTarget));
            var dsv = GetRequiredDSV(depthTarget, depthSlice, nameof(depthTarget));

            if (IsSameSingleTargetState(rtv, dsv))
            {
                CurrentTarget = colorTarget;
                return;
            }

            ClearActiveRenderTargets();

            activeRTVs[0] = rtv;
            activeRTVCount = 1;
            activeDSV = dsv;
            CurrentTarget = colorTarget;

            context.OMSetRenderTargets(1, activeRTVs, activeDSV);
        }

        public void SetColorTargetOnly(D3D11Texture target)
        {
            SetColorTargetSliceOnly(target, 0);
        }

        public void SetColorTargetSliceOnly(D3D11Texture colorTarget, int slice)
        {
            var rtv = GetRequiredRTV(colorTarget, slice, nameof(colorTarget));

            if (IsSameSingleTargetState(rtv, null))
            {
                CurrentTarget = colorTarget;
                return;
            }

            ClearActiveRenderTargets();

            activeRTVs[0] = rtv;
            activeRTVCount = 1;
            activeDSV = null;
            CurrentTarget = colorTarget;

            context.OMSetRenderTargets(1, activeRTVs, null);
        }

        public void SetDepthTargetOnly(D3D11Texture depthTarget)
        {
            SetDepthTargetSliceOnly(depthTarget, 0);
        }

        public void SetDepthTargetSliceOnly(D3D11Texture depthTarget, int slice)
        {
            var dsv = GetRequiredDSV(depthTarget, slice, nameof(depthTarget));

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

        public void SetColorsAndDepthTargets(D3D11Texture[] colorTargets, D3D11Texture depthTarget)
        {
            ValidateColorTargetsArray(colorTargets);
            var dsv = GetRequiredDSV(depthTarget, 0, nameof(depthTarget));

            CacheRenderTargetViews(colorTargets);

            if (!IsSameMultiTargetState(colorTargets.Length, dsv))
                ApplyMultiTargetState(colorTargets.Length, dsv);

            CurrentTarget = colorTargets[0];

            ClearRenderTargetCache(colorTargets.Length);
        }

        public void SetViewport(int x, int y, int width, int height)
        {
            if (width <= 0 || height <= 0)
                return;

            context.RSSetViewport(x, y, width, height);
        }

        public void ClearRenderTarget(D3D11Texture target, ColorHDR color)
        {
            ArgumentNullException.ThrowIfNull(target);

            if (target.RenderTargetViews == null)
                return;

            var color4 = FromColorHDR(color);
            foreach (var rtv in target.RenderTargetViews)
            {
                if (rtv != null)
                    context.ClearRenderTargetView(rtv, color4);
            }
        }

        public void ClearRenderTargetSlice(D3D11Texture target, int slice, ColorHDR color)
        {
            var rtv = GetRequiredRTV(target, slice, nameof(target));

            context.ClearRenderTargetView(rtv, FromColorHDR(color));
        }

        public void ClearRenderTargets(D3D11Texture[] targets, ColorHDR color)
        {
            if (targets == null || targets.Length == 0)
                return;

            foreach (var target in targets)
                ClearRenderTarget(target, color);
        }

        public void ClearDepthBuffer(D3D11Texture depthTarget, float depth = 1.0f)
        {
            ArgumentNullException.ThrowIfNull(depthTarget);

            if (depthTarget.DepthStencilViews == null)
                return;

            foreach (var dsv in depthTarget.DepthStencilViews)
            {
                if (dsv != null)
                    context.ClearDepthStencilView(dsv, DepthStencilClearFlags.Depth, depth, 0);
            }
        }

        public void ClearDepthBufferSlice(D3D11Texture depthTarget, int slice, float depth = 1.0f)
        {
            var dsv = GetRequiredDSV(depthTarget, slice, nameof(depthTarget));
            context.ClearDepthStencilView(dsv, DepthStencilClearFlags.Depth, depth, 0);
        }

        public void ResetTracking()
        {
            ClearActiveRenderTargets();
            ClearRenderTargetCache(MaxRenderTargets);

            activeRTVCount = 0;
            activeDSV = null;
            CurrentTarget = null;
        }

        private static ID3D11RenderTargetView GetRequiredRTV(D3D11Texture target, int slice, string paramName)
        {
            ArgumentNullException.ThrowIfNull(target, paramName);

            var rtv = target.GetRenderTargetViewSlice(slice);

            return rtv ?? throw new ArgumentException($"Render target не содержит RTV для слайса {slice}", paramName);
        }

        private static ID3D11DepthStencilView GetRequiredDSV(D3D11Texture depthTarget, int slice, string paramName)
        {
            ArgumentNullException.ThrowIfNull(depthTarget, paramName);

            var dsv = depthTarget.GetDepthStencilViewSlice(slice);

            return dsv ?? throw new ArgumentException($"Depth target не содержит DSV для слайса {slice}", paramName);
        }

        private static void ValidateColorTargetsArray(D3D11Texture[] colorTargets)
        {
            ArgumentNullException.ThrowIfNull(colorTargets);

            if (colorTargets.Length == 0)
                throw new ArgumentException("Необходимо указать хотя бы один color target", nameof(colorTargets));

            if (colorTargets.Length > MaxRenderTargets)
                throw new ArgumentOutOfRangeException(nameof(colorTargets), $"Количество color targets не может превышать {MaxRenderTargets}");

            for (int i = 0; i < colorTargets.Length; i++)
                ArgumentNullException.ThrowIfNull(colorTargets[i], $"{nameof(colorTargets)}[{i}]");
        }

        private void CacheRenderTargetViews(D3D11Texture[] colorTargets)
        {
            for (int i = 0; i < colorTargets.Length; i++)
                pendingRTVs[i] = GetRequiredRTV(colorTargets[i], 0, $"{nameof(colorTargets)}[{i}]");
        }

        private bool IsSameSingleTargetState(ID3D11RenderTargetView rtv, ID3D11DepthStencilView? dsv)
        {
            return activeRTVCount == 1 && activeRTVs[0] == rtv && activeDSV == dsv;
        }

        private bool IsSameDepthOnlyState(ID3D11DepthStencilView dsv)
        {
            return activeRTVCount == 0 && activeDSV == dsv;
        }

        private bool IsSameMultiTargetState(int targetCount, ID3D11DepthStencilView dsv)
        {
            if (activeRTVCount != targetCount || activeDSV != dsv)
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

        private static Color4 FromColorHDR(ColorHDR color)
        {
            return new Color4(color.R, color.G, color.B, color.A);
        }
    }
}