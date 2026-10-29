using Core.Render;
using Core.Render.States.RenderStates;
using Platform.Render.DirectX11.States;
using Vortice.Direct3D11;

namespace Platform.Render.DirectX11;

public class D3D11RenderStateService : IRenderStateService, IDisposable
{
    private readonly ID3D11DeviceContext deviceContext;
    private readonly D3D11FactoryContext factoryContext;

    private readonly Dictionary<RasterizerStateDescription, D3D11RasterizerState> rasterizerCache = [];
    private readonly Dictionary<DepthStencilStateDescription, D3D11DepthStencilState> depthStencilCache = [];
    private readonly Dictionary<BlendStateDescription, D3D11BlendState> blendCache = [];

    private ID3D11RasterizerState activeRasterizer;
    private ID3D11DepthStencilState activeDepthStencil;
    private ID3D11BlendState activeBlend;

    public D3D11RenderStateService(ID3D11DeviceContext deviceContext, D3D11FactoryContext factoryContext)
    {
        this.deviceContext = deviceContext;
        this.factoryContext = factoryContext;
    }

    public void SetRasterizerState(RasterizerStateDescription description)
    {
        if (!rasterizerCache.TryGetValue(description, out var state))
        {
            state = (D3D11RasterizerState)factoryContext.RenderStates.CreateRasterizerState(description);
            rasterizerCache[description] = state;
        }

        var nativeState = state.State;

        if (activeRasterizer == nativeState)
            return;

        activeRasterizer = nativeState;
        deviceContext.RSSetState(nativeState);
    }

    public void SetDepthStencilState(DepthStencilStateDescription description)
    {
        if (!depthStencilCache.TryGetValue(description, out var state))
        {
            state = (D3D11DepthStencilState)factoryContext.RenderStates.CreateDepthStencilState(description);
            depthStencilCache[description] = state;
        }

        var nativeState = state.State;

        if (activeDepthStencil == nativeState)
            return;

        activeDepthStencil = nativeState;
        deviceContext.OMSetDepthStencilState(nativeState);
    }

    public void SetBlendState(BlendStateDescription description)
    {
        if (!blendCache.TryGetValue(description, out var state))
        {
            state = (D3D11BlendState)factoryContext.RenderStates.CreateBlendState(description);
            blendCache[description] = state;
        }

        var nativeState = state.State;
        if (activeBlend == nativeState)
            return;

        activeBlend = nativeState;
        deviceContext.OMSetBlendState(nativeState);
    }

    public void ResetRasterizerState()
    {
        if (activeRasterizer == null)
            return;

        activeRasterizer = null;
        deviceContext.RSSetState(null);
    }

    public void ResetDepthStencilState()
    {
        if (activeDepthStencil == null)
            return;

        activeDepthStencil = null;
        deviceContext.OMSetDepthStencilState(null);
    }

    public void ResetBlendState()
    {
        if (activeBlend == null)
            return;

        activeBlend = null;
        deviceContext.OMSetBlendState(null);
    }

    public void ResetRenderStates()
    {
        ResetRasterizerState();
        ResetDepthStencilState();
        ResetBlendState();
    }

    public void Dispose()
    {
        foreach (var state in rasterizerCache.Values)
            state?.Dispose();
        foreach (var state in depthStencilCache.Values)
            state?.Dispose();
        foreach (var state in blendCache.Values)
            state?.Dispose();

        rasterizerCache.Clear();
        depthStencilCache.Clear();
        blendCache.Clear();

        activeRasterizer = null;
        activeDepthStencil = null;
        activeBlend = null;
    }
}