using Core.Math.Color;
using Core.Render;
using Core.Render.Device;
using Core.Render.Frame;
using Core.Render.Textures;
using Core.Resource.Loaders;
using Core.Resource.Textures;
using Platform.Render.DirectX11.Buffers;
using Platform.Render.DirectX11.Materials;
using Platform.Render.DirectX11.Meshes;
using Platform.Render.DirectX11.Shaders;
using Platform.Render.DirectX11.States;
using Platform.Render.DirectX11.Textures;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Platform.Render.DirectX11;

public class D3D11Device : IRenderDevice, IFrameService
{
    private const FeatureLevel D3D11FeatureLevel = FeatureLevel.Level_11_0;
    private const int SwapChainBufferCount = 2;
    private const Format SwapChainFormat = Format.R8G8B8A8_UNorm;

    private IDXGISwapChain1 swapChain;

    private ID3D11Device device;
    private ID3D11DeviceContext deviceContext;
    private D3D11Texture mainTarget;
    private D3D11Texture depthTarget;
    private int width, height;
    private nint windowHandle;
    private uint vSyncInterval;

    private D3D11Adapter adapter;
    private List<D3D11Adapter> adaptersCache;

    private D3D11TextureFactory textureFactory;
    private D3D11BufferFactory bufferFactory;
    private D3D11MaterialFactory materialFactory;
    private D3D11MeshFactory meshFactory;
    private D3D11ShaderProgramFactory shaderFactory;
    private D3D11SamplerStateFactory samplerFactory;
    private D3D11RenderStateFactory stateFactory;
    private D3D11ShaderCompiler compiler;

    private D3D11FactoryContext factoryContext;

    public D3D11TextureFactory TextureFactory => textureFactory;
    public D3D11BufferFactory BufferFactory => bufferFactory;
    public D3D11MaterialFactory MaterialFactory => materialFactory;
    public D3D11ShaderProgramFactory ShaderFactory => shaderFactory;
    public D3D11MeshFactory MeshFactory => meshFactory;
    public D3D11SamplerStateFactory SamplerFactory => samplerFactory;
    public D3D11RenderStateFactory StateFactory => stateFactory;

    public ITexture MainTarget => mainTarget;
    public ITexture DepthTarget => depthTarget;
    public IDXGISwapChain1 SwapChain => swapChain;
    public ID3D11DeviceContext Context => deviceContext;
    public ID3D11Device Device => device;

    public IFactoryContext FactoryContext => factoryContext;
    public int Width => width;
    public int Height => height;
    public nint WindowHandle => windowHandle;
    IRenderAdapter IRenderDevice.Adapter => adapter;
    public D3D11Adapter Adapter => adapter;

    public void Initialize(nint windowHandle, int width, int height, ITextLoader textLoader, IRenderAdapter adapter = null)
    {
        ValidateWindowHandle(windowHandle);
        ValidateSize(width, height);

        this.adapter = (D3D11Adapter)adapter ?? SelectBestAdapter();

        CreateDevice(this.adapter.NativeAdapter);

        textureFactory = new D3D11TextureFactory(device);
        bufferFactory = new D3D11BufferFactory(device, deviceContext);
        materialFactory = new D3D11MaterialFactory();
        meshFactory = new D3D11MeshFactory();
        compiler = new D3D11ShaderCompiler(textLoader);
        shaderFactory = new D3D11ShaderProgramFactory(device, BufferFactory, compiler);
        stateFactory = new D3D11RenderStateFactory(device);
        samplerFactory = new D3D11SamplerStateFactory(device);

        factoryContext = new D3D11FactoryContext(this);

        SetWindowHandle(windowHandle, width, height);
    }

    public IReadOnlyList<D3D11Adapter> GetValidAdapters()
    {
        adaptersCache ??= CreateAdaptersCache();
        return adaptersCache;
    }

    IReadOnlyList<IRenderAdapter> IRenderDevice.GetValidAdapters()
    {
        return GetValidAdapters().Cast<IRenderAdapter>().ToList();
    }

    public void Present()
    {
        swapChain.Present(vSyncInterval, PresentFlags.None);
    }

    public void BeginFrame() 
    { 
    
    }

    public void EndFrame() 
    { 
    
    }

    public void SetVSync(uint interval)
    {
        vSyncInterval = interval;
    }

    public void SetVSync(bool value)
    {
        vSyncInterval = value ? 1u : 0u;
    }

    public uint GetVSync()
    {
        return vSyncInterval;
    }

    bool IRenderDevice.GetVSync()
    {
        return vSyncInterval > 0;
    }

    public void Resize(int width, int height)
    {
        ValidateSize(width, height);

        if (width == this.width && height == this.height)
            return;

        this.width = width;
        this.height = height;

        DisposeSystemTargets();

        swapChain.ResizeBuffers(SwapChainBufferCount, (uint)width, (uint)height, SwapChainFormat, SwapChainFlags.None);

        CreateSystemTargets(width, height);
    }

    public void SetWindowHandle(nint windowHandle, int width, int height)
    {
        ValidateWindowHandle(windowHandle);
        ValidateSize(width, height);

        if (this.windowHandle == windowHandle &&
            this.width == width &&
            this.height == height)
            return;

        this.windowHandle = windowHandle;
        this.width = width;
        this.height = height;

        CreateSwapChainAndTargets(windowHandle, width, height);
    }

    public void Dispose()
    {
        DisposeSystemTargets();
        swapChain?.Dispose();
        deviceContext?.Dispose();
        device?.Dispose();

        DisposeAdaptersCache();
    }

    private void CreateSwapChainAndTargets(nint windowHandle, int width, int height)
    {
        DisposeSystemTargets();
        swapChain?.Dispose();

        swapChain = CreateSwapChain(windowHandle, width, height);
        CreateSystemTargets(width, height);
    }

    private void CreateSystemTargets(int width, int height)
    {
        var backBuffer = swapChain.GetBuffer<ID3D11Texture2D>(0);
        var rtv = device.CreateRenderTargetView(backBuffer);

        var sizeDescription = TextureSize.Absolute(width, height);

        var mainDesc = new TextureDescription(
            sizeDescription, 1, 1,
            TextureClear.ColorTarget(ColorHDR.Black),
            TextureFormat.Rgba32, TextureDimension.Texture2D,
            TextureBindFlags.RenderTarget | TextureBindFlags.ShaderResource, 1);

        mainTarget = new D3D11Texture(mainDesc, backBuffer, rtvs: [rtv]);

        var depthDesc = new TextureDescription(
            sizeDescription, 1, 1,
            TextureClear.DepthTarget(1.0f),
            TextureFormat.Depth24Stencil8, TextureDimension.Texture2D,
            TextureBindFlags.DepthStencil | TextureBindFlags.ShaderResource, 1);

        depthTarget = (D3D11Texture)textureFactory.CreateTexture(depthDesc);
    }

    private void DisposeSystemTargets()
    {
        mainTarget?.Dispose();
        depthTarget?.Dispose();

        mainTarget = null;
        depthTarget = null;
    }

    private void CreateDevice(IDXGIAdapter1 nativeAdapter)
    {
        CreateDX11Device(nativeAdapter, [D3D11FeatureLevel], out device, out _, out deviceContext);

        if (Device == null || Context == null)
            throw new InvalidOperationException("D3D11 устройство не создано");
    }

    private IDXGISwapChain1 CreateSwapChain(nint windowHandle, int width, int height)
    {
        var desc = new SwapChainDescription1
        {
            Width = (uint)width,
            Height = (uint)height,
            Format = SwapChainFormat,
            SampleDescription = new SampleDescription(1, 0),
            BufferCount = SwapChainBufferCount,
            SwapEffect = SwapEffect.Discard,
            BufferUsage = Usage.RenderTargetOutput
        };

        using var factory = DXGI.CreateDXGIFactory1<IDXGIFactory2>();
        return factory.CreateSwapChainForHwnd(Device, windowHandle, desc);
    }

    private void DisposeAdaptersCache()
    {
        if (adaptersCache != null)
        {
            foreach (var adapter in adaptersCache)
                adapter.Dispose();

            adaptersCache = null;
        }
    }

    private static List<D3D11Adapter> CreateAdaptersCache()
    {
        using var factory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
        var result = new List<D3D11Adapter>();

        for (uint i = 0; ; i++)
        {
            var hr = factory.EnumAdapters1(i, out var nativeAdapter);
            if (hr.Failure || nativeAdapter == null)
                break;

            var desc = nativeAdapter.Description1;

            if (!IsValidAdapter(desc))
            {
                nativeAdapter.Dispose();
                continue;
            }

            var testResult = CreateDX11Device(nativeAdapter, [D3D11FeatureLevel], out var testDevice, out _, out _);
            if (!testResult.Success)
            {
                nativeAdapter.Dispose();
                continue;
            }
            testDevice.Dispose();

            result.Add(new D3D11Adapter(nativeAdapter));
        }

        return result;
    }

    private static D3D11Adapter SelectBestAdapter()
    {
        using var factory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
        var validAdapters = new List<IDXGIAdapter1>();

        for (uint i = 0; ; i++)
        {
            var hr = factory.EnumAdapters1(i, out var nativeAdapter);
            if (hr.Failure || nativeAdapter == null)
                break;

            var desc = nativeAdapter.Description1;

            if (!IsValidAdapter(desc))
            {
                nativeAdapter.Dispose();
                continue;
            }

            var result = CreateDX11Device(nativeAdapter, [D3D11FeatureLevel], out var testDevice, out _, out _);
            if (!result.Success)
            {
                nativeAdapter.Dispose();
                continue;
            }
            testDevice.Dispose();

            validAdapters.Add(nativeAdapter);
        }

        if (validAdapters.Count == 0)
            throw new InvalidOperationException("Не найдено подходящих графических адаптеров");

        var selected = validAdapters.FirstOrDefault(a => IsDiscreteAdapter(a.Description1)) ?? validAdapters[0];

        foreach (var nativeAdapter in validAdapters)
        {
            if (nativeAdapter != selected)
                nativeAdapter.Dispose();
        }

        return new D3D11Adapter(selected);
    }

    private static bool IsValidAdapter(AdapterDescription1 desc)
    {
        return (desc.Flags & AdapterFlags.Software) == 0 || (desc.Flags & AdapterFlags.Remote) == 0;
    }

    private static bool IsDiscreteAdapter(AdapterDescription1 desc)
    {
        return desc.DedicatedVideoMemory.Value > 0 && desc.DedicatedSystemMemory.Value == 0;
    }

    private static SharpGen.Runtime.Result CreateDX11Device(
        IDXGIAdapter1 adapter,
        FeatureLevel[] featureLevels,
        out ID3D11Device device,
        out FeatureLevel featureLevel,
        out ID3D11DeviceContext deviceContext)
    {
        return D3D11.D3D11CreateDevice(
            adapter, DriverType.Unknown,
            DeviceCreationFlags.None,
            featureLevels,
            out device, out featureLevel, out deviceContext);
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