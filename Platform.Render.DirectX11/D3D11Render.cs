using Core.Math.Color;
using Core.Render;
using Core.Render.Buffers;
using Core.Render.Device;
using Core.Render.Frame;
using Core.Render.Shaders;
using Core.Render.States.RenderStates;
using Core.Render.Textures;
using Core.Resource.Geometries;
using Core.Resource.Loaders;

namespace Platform.Render.DirectX11;

public class D3D11Render : IRender
{
    private D3D11Device device;
    private D3D11RenderStateService stateService;
    private D3D11TargetService targetService;
    private D3D11DrawService drawService;
    private D3D11FactoryContext factoryContext;

    public IFactoryContext FactoryContext => factoryContext;
    public int Width => device.Width;
    public int Height => device.Height;
    public nint WindowHandle => device.WindowHandle;
    public IRenderAdapter Adapter => device.Adapter;
    public ITexture MainTarget => device.MainTarget;
    public ITexture DepthTarget => device.DepthTarget;
    public ITexture CurrentTarget => targetService.CurrentTarget;
    public ITexture CurrentDepthTarget => targetService.CurrentDepthTarget;

    public void Initialize(nint windowHandle, int width, int height, ITextLoader textLoader, IRenderAdapter adapter = null)
    {
        ValidateWindowHandle(windowHandle);
        ValidateSize(width, height);

        device = new D3D11Device();
        device.Initialize(windowHandle, width, height, textLoader, adapter);

        factoryContext = new D3D11FactoryContext(device);
        stateService = new D3D11RenderStateService(device.Context, factoryContext);
        targetService = new D3D11TargetService(device.Context);
        drawService = new D3D11DrawService(device.Context, device.BufferFactory, device.SamplerFactory);

        SetupDefaultTargets(width, height);

        ClearColorTargetSlice(device.MainTarget, 0, ColorHDR.Black);
        ClearDepthTargetSlice(device.DepthTarget, 0, 1);
    }

    public void Resize(int width, int height)
    {
        ValidateSize(width, height);

        targetService.ResetTracking();
        drawService.ResetTracking();
        device.Resize(width, height);

        SetupDefaultTargets(width, height);
    }

    public void SetWindowHandle(nint windowHandle, int width, int height)
    {
        ValidateWindowHandle(windowHandle);
        ValidateSize(width, height);

        targetService.ResetTracking();
        drawService.ResetTracking();
        device.SetWindowHandle(windowHandle, width, height);

        SetupDefaultTargets(width, height);

        ClearColorTargetSlice(device.MainTarget, 0, ColorHDR.Black);
        ClearDepthTargetSlice(device.DepthTarget, 0, 1);
    }

    public void SetVSync(bool value)
    {
        device.SetVSync(value);
    }

    public bool GetVSync()
    {
        return device.GetVSync() != 0u;
    }

    public IReadOnlyList<IRenderAdapter> GetValidAdapters()
    {
        return device.GetValidAdapters();
    }

    public void BeginFrame() { }

    public void EndFrame() { }

    public void Present()
    {
        device.Present();
    }

    public void Draw(IBuffer vertexBuffer, IShaderProgram shader)
    {
        drawService.Draw(vertexBuffer, shader);
    }

    public void DrawIndexed(IBuffer vertexBuffer, IBuffer indexBuffer, IShaderProgram shader, RenderPrimitiveTopology topology)
    {
        drawService.DrawIndexed(vertexBuffer, indexBuffer, shader, topology);
    }

    public void SetColorAndDepthTarget(ITexture target, ITexture depthTarget)
    {
        targetService.SetColorAndDepthTarget(target, depthTarget);
    }

    public void SetColorsAndDepthTargets(ITexture[] colorTargets, ITexture depthTarget)
    {
        targetService.SetColorsAndDepthTargets(colorTargets, depthTarget);
    }

    public void SetColorTargetOnly(ITexture target)
    {
        targetService.SetColorTargetOnly(target);
    }

    public void SetDepthTargetOnly(ITexture depthTarget)
    {
        targetService.SetDepthTargetOnly(depthTarget);
    }

    public void SetColorAndDepthTargetSlice(ITexture target, int colorSlice, ITexture depthTarget, int depthSlice)
    {
        targetService.SetColorAndDepthTargetSlice(target, colorSlice, depthTarget, depthSlice);
    }

    public void SetColorTargetSliceOnly(ITexture target, int slice)
    {
        targetService.SetColorTargetSliceOnly(target, slice);
    }

    public void SetDepthTargetSliceOnly(ITexture depthTarget, int slice)
    {
        targetService.SetDepthTargetSliceOnly(depthTarget, slice);
    }

    public void ClearColorTarget(ITexture target, ColorHDR color)
    {
        targetService.ClearColorTarget(target, color);
    }

    public void ClearColorTargets(ITexture[] targets, ColorHDR color)
    {
        targetService.ClearColorTargets(targets, color);
    }

    public void ClearDepthTarget(ITexture depthTarget, float depth = 1.0f)
    {
        targetService.ClearDepthTarget(depthTarget, depth);
    }

    public void ClearColorTargetSlice(ITexture target, int slice, ColorHDR color)
    {
        targetService.ClearColorTargetSlice(target, slice, color);
    }

    public void ClearDepthTargetSlice(ITexture depthTarget, int slice, float depth = 1.0f)
    {
        targetService.ClearDepthTargetSlice(depthTarget, slice, depth);
    }

    public void SetViewport(int x, int y, int width, int height)
    {
        targetService.SetViewport(x, y, width, height);
    }

    public void SetRasterizerState(RasterizerStateDescription description)
    {
        stateService.SetRasterizerState(description);
    }

    public void SetBlendState(BlendStateDescription description)
    {
        stateService.SetBlendState(description);
    }

    public void SetDepthStencilState(DepthStencilStateDescription description)
    {
        stateService.SetDepthStencilState(description);
    }

    public void ResetRasterizerState()
    {
        stateService.ResetRasterizerState();
    }

    public void ResetBlendState()
    {
        stateService.ResetBlendState();
    }

    public void ResetDepthStencilState()
    {
        stateService.ResetDepthStencilState();
    }

    public void ResetRenderStates()
    {
        stateService.ResetRenderStates();
    }

    public void Dispose()
    {
        stateService?.Dispose();
        targetService?.ResetTracking();
        drawService?.Dispose();
        device?.Dispose();
    }

    private void SetupDefaultTargets(int width, int height)
    {
        SetViewport(0, 0, width, height);
        SetColorAndDepthTargetSlice(device.MainTarget, 0, device.DepthTarget, 0);
    }

    private static void ValidateWindowHandle(nint windowHandle)
    {
        if (windowHandle == nint.Zero)
            throw new ArgumentException("WindowHandle не может быть Zero");
    }

    private static void ValidateSize(int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Размеры окна должны быть положительными");
    }
}