using Core.Math.Color;
using Core.Render;
using Core.Render.Textures;
using Platform.Render.DirectX11.Adapters;
using Platform.Render.DirectX11.Textures;
using Vortice.Direct3D11;

namespace Platform.Render.DirectX11;

public class D3D11TargetService : ITargetService
{
    private const int MaxRenderTargets = 8;
    private readonly ID3D11DeviceContext context;
    private readonly ID3D11RenderTargetView[] pendingRTVs = new ID3D11RenderTargetView[MaxRenderTargets];
    private readonly ID3D11RenderTargetView[] activeRTVs = new ID3D11RenderTargetView[MaxRenderTargets];
    private int activeRTVCount;
    private ID3D11DepthStencilView? activeDSV;
    private int currentViewportWidth;
    private int currentViewportHeight;

    public ITexture CurrentTarget { get; private set; }
    public ITexture CurrentDepthTarget { get; private set; }

    public D3D11TargetService(ID3D11DeviceContext context)
    {
        this.context = context;
    }

    public void SetColorAndDepthTarget(ITexture target, ITexture depthTarget)
    {
        SetColorAndDepthTargetSlice(target, 0, depthTarget, 0);
    }

    public void SetColorTargetOnly(ITexture target)
    {
        SetColorTargetSliceOnly(target, 0);
    }

    public void SetDepthTargetOnly(ITexture depthTarget)
    {
        SetDepthTargetSliceOnly(depthTarget, 0);
    }

    public void SetColorAndDepthTargetSlice(ITexture target, int colorSlice, ITexture depthTarget, int depthSlice)
    {
        var colorTarget = (D3D11Texture)target;
        var depthTargetD3D = (D3D11Texture)depthTarget;
        var rtv = GetRequiredRTV(colorTarget, colorSlice, nameof(target));
        var dsv = GetRequiredDSV(depthTargetD3D, depthSlice, nameof(depthTarget));

        if (IsSameSingleTargetState(rtv, dsv))
        {
            CurrentTarget = colorTarget;
            CurrentDepthTarget = depthTargetD3D;
            return;
        }

        ClearActiveRenderTargets();

        activeRTVs[0] = rtv;
        activeRTVCount = 1;
        activeDSV = dsv;

        CurrentTarget = colorTarget;
        CurrentDepthTarget = depthTargetD3D;

        context.OMSetRenderTargets(1, activeRTVs, activeDSV);
        SetViewportSafe(colorTarget.Width, colorTarget.Height);
    }

    public void SetColorTargetSliceOnly(ITexture target, int slice)
    {
        var colorTarget = (D3D11Texture)target;
        var rtv = GetRequiredRTV(colorTarget, slice, nameof(target));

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

        context.OMSetRenderTargets(1, activeRTVs, activeDSV);
        SetViewportSafe(colorTarget.Width, colorTarget.Height);
    }

    public void SetDepthTargetSliceOnly(ITexture target, int slice)
    {
        var depthTarget = (D3D11Texture)target;
        var dsv = GetRequiredDSV(depthTarget, slice, nameof(target));

        if (IsSameDepthOnlyState(dsv))
        {
            CurrentTarget = null;
            CurrentDepthTarget = depthTarget;
            return;
        }

        ClearActiveRenderTargets();

        activeRTVCount = 0;
        activeDSV = dsv;

        CurrentTarget = null;
        CurrentDepthTarget = depthTarget;

        context.OMSetRenderTargets(0, activeRTVs, activeDSV);
        SetViewportSafe(depthTarget.Width, depthTarget.Height);
    }

    public void SetColorsAndDepthTargets(ITexture[] colorTargets, ITexture depthTarget)
    {
        var d3dColorTargets = colorTargets.Cast<D3D11Texture>().ToArray();
        var depthTargetD3D = (D3D11Texture)depthTarget;

        ValidateColorTargetsArray(d3dColorTargets);
        var dsv = GetRequiredDSV(depthTargetD3D, 0, nameof(depthTarget));

        CacheRenderTargetViews(d3dColorTargets);

        if (!IsSameMultiTargetState(d3dColorTargets.Length, dsv))
            ApplyMultiTargetState(d3dColorTargets.Length, dsv);

        CurrentTarget = d3dColorTargets[0];
        CurrentDepthTarget = depthTargetD3D;

        SetViewportSafe(d3dColorTargets[0].Width, d3dColorTargets[0].Height);

        ClearRenderTargetCache(d3dColorTargets.Length);
    }

    public void ClearColorTarget(ITexture target, ColorHDR color)
    {
        var d3dTarget = (D3D11Texture)target;
        ArgumentNullException.ThrowIfNull(d3dTarget);

        if (d3dTarget.RenderTargetViews == null)
            return;

        var color4 = D3D11Color4Adapter.FromColorHDR(color);
        foreach (var rtv in d3dTarget.RenderTargetViews)
        {
            if (rtv != null)
                context.ClearRenderTargetView(rtv, color4);
        }
    }

    public void ClearColorTargetSlice(ITexture target, int slice, ColorHDR color)
    {
        var d3dTarget = (D3D11Texture)target;
        var rtv = GetRequiredRTV(d3dTarget, slice, nameof(target));

        context.ClearRenderTargetView(rtv, D3D11Color4Adapter.FromColorHDR(color));
    }

    public void ClearColorTargets(ITexture[] targets, ColorHDR color)
    {
        if (targets == null || targets.Length == 0)
            return;

        foreach (var target in targets)
            ClearColorTarget(target, color);
    }

    public void ClearDepthTarget(ITexture depthTarget, float depth = 1.0f)
    {
        var d3dDepthTarget = (D3D11Texture)depthTarget;
        ArgumentNullException.ThrowIfNull(d3dDepthTarget);

        if (d3dDepthTarget.DepthStencilViews == null)
            return;

        foreach (var dsv in d3dDepthTarget.DepthStencilViews)
        {
            if (dsv != null)
                context.ClearDepthStencilView(dsv, DepthStencilClearFlags.Depth, depth, 0);
        }
    }

    public void ClearDepthTargetSlice(ITexture depthTarget, int slice, float depth = 1.0f)
    {
        var d3dDepthTarget = (D3D11Texture)depthTarget;
        var dsv = GetRequiredDSV(d3dDepthTarget, slice, nameof(depthTarget));
        context.ClearDepthStencilView(dsv, DepthStencilClearFlags.Depth, depth, 0);
    }

    public void SetViewport(int x, int y, int width, int height)
    {
        if (width <= 0 || height <= 0)
            return;

        SetViewportSafe(width, height);
    }

    public void ResetTracking()
    {
        ClearActiveRenderTargets();
        ClearRenderTargetCache(MaxRenderTargets);

        activeRTVCount = 0;
        activeDSV = null;
        CurrentTarget = null;
        CurrentDepthTarget = null;
        currentViewportWidth = 0;
        currentViewportHeight = 0;
    }

    private void SetViewportSafe(int width, int height)
    {
        if (currentViewportWidth == width && currentViewportHeight == height)
            return;

        currentViewportWidth = width;
        currentViewportHeight = height;

        context.RSSetViewport(0, 0, width, height);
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
}