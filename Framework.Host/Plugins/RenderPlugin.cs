using Core.ECS;
using Core.Host;
using Core.Render;
using Core.Render.Device;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Resource;
using Core.Resource.Loaders;
using Engine.Render;
using Engine.Render.Graph;

namespace Framework.Host.Plugins;

public class RenderPlugin : PluginBase
{
    private const string DefaultShaderCachePath = "Resources/Data/Shaders/Cache";

    private readonly IRender renderer;
    private readonly List<IGraphPass> passes;
    private readonly List<IFrameCommandCollector> collectors;

    private IEngineHost engine;
    private IEngineConfigurator config;
    private IResourceRegistry resourceService;
    private RenderDataCache renderDataService;
    private RenderGraph renderGraph;
    private RenderPipeline renderService;

    private int pendingWidth;
    private int pendingHeight;
    private nint pendingWindowHandle;
    private volatile bool resizeRequested;
    private volatile bool windowHandleRequested;

    internal RenderPlugin(
        IRender renderer,
        List<IGraphPass> passes,
        List<IFrameCommandCollector> collectors,
        List<Action<IEngineConfigurator>> configActions) : base(configActions)
    {
        this.renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
        this.passes = passes ?? throw new ArgumentNullException(nameof(passes));
        this.collectors = collectors ?? throw new ArgumentNullException(nameof(collectors));
    }

    public override string Name => "Render";

    public override IReadOnlyCollection<string> RequiredServiceKeys =>
    [
        ConfiguratorKeys.ResourceRegistry.Key
    ];

    public override IReadOnlyCollection<string> ProvidedServiceKeys =>
    [
        ConfiguratorKeys.Render.Key
    ];

    public int Width => renderer?.Width ?? 0;
    public int Height => renderer?.Height ?? 0;
    public nint WindowHandle => renderer?.WindowHandle ?? nint.Zero;
    public IRenderAdapter Adapter => renderer?.Adapter;

    public override void Initialize(IEngineHost engine)
    {
        ValidateRenderer();

        this.engine = engine;
        config = engine.Configurator;
        resourceService = config.Get(ConfiguratorKeys.ResourceRegistry);

        InitializeRenderPipeline();

        config.Set(ConfiguratorKeys.Render, renderer);
    }

    public override void Shutdown()
    {
        DisposeRenderPipeline();

        renderer.Dispose();
        config = null;
        resourceService = null;
        engine = null;
    }

    public void Update(IEntityDatabase database)
    {
        if (database == null)
            return;

        ValidateRenderService();

        if (windowHandleRequested)
        {
            windowHandleRequested = false;
            resizeRequested = false;
            ApplyWindowHandleChange(pendingWindowHandle, pendingWidth, pendingHeight);
        }
        else if (resizeRequested)
        {
            resizeRequested = false;
            ApplyResize(pendingWidth, pendingHeight);
        }

        renderService.Update(database);
    }

    public void Render()
    {
        ValidateRenderer();
        ValidateRenderService();

        renderer.BeginFrame();
        renderService.Execute();
        renderer.EndFrame();
        renderer.Present();
    }

    public void SetVSync(bool enabled)
    {
        ValidateRenderer();

        renderer.SetVSync(enabled);
        config.Set(ConfiguratorKeys.VSync, enabled);
    }

    public bool GetVSync()
    {
        ValidateRenderer();

        return renderer.GetVSync();
    }

    public IReadOnlyList<IRenderAdapter> GetValidAdapters()
    {
        ValidateRenderer();

        return renderer.GetValidAdapters();
    }

    public void SetAdapter(IRenderAdapter adapter)
    {
        ValidateRenderer();
        ValidateAdapter(adapter);

        config.Set(ConfiguratorKeys.Adapter, adapter);
        RefreshRender();
    }

    public void RefreshRender()
    {
        ValidateEngine();

        DisposeRenderPipeline();
        InitializeRenderPipeline();
    }

    public void Resize(int width, int height)
    {
        ValidateSize(width, height);

        pendingWidth = width;
        pendingHeight = height;
        resizeRequested = true;
    }

    public void SetWindowHandle(nint windowHandle, int width, int height)
    {
        ValidateWindowHandle(windowHandle);
        ValidateSize(width, height);

        pendingWindowHandle = windowHandle;
        pendingWidth = width;
        pendingHeight = height;
        windowHandleRequested = true;
    }

    private void InitializeRenderPipeline()
    {
        var windowHandle = config.Get<nint>(ConfiguratorKeys.WindowHandle);
        var width = config.Get<int>(ConfiguratorKeys.Width);
        var height = config.Get<int>(ConfiguratorKeys.Height);
        var textLoader = config.Get<ITextLoader>(ConfiguratorKeys.TextLoader);
        var adapter = config.Get<IRenderAdapter>(ConfiguratorKeys.Adapter, null);
        var vSync = config.Get(ConfiguratorKeys.VSync, true);
        var shaderCachePath = config.Get(ConfiguratorKeys.ShaderCachePath, DefaultShaderCachePath);

        renderer.Initialize(windowHandle, width, height, textLoader, adapter);
        renderer.SetVSync(vSync);

        renderDataService = new RenderDataCache(resourceService, renderer.FactoryContext, shaderCachePath);
        renderGraph = new RenderGraph(renderer);

        foreach (var pass in passes)
            renderGraph.AddPass(pass);

        renderService = new RenderPipeline(renderer, renderGraph, renderDataService, resourceService);

        foreach (var collector in collectors)
            renderService.RegisterCollector(collector);
    }

    private void DisposeRenderPipeline()
    {
        renderGraph?.Dispose();
        renderDataService?.Dispose();

        renderService = null;
        renderGraph = null;
        renderDataService = null;
    }

    private void ApplyResize(int width, int height)
    {
        UpdateConfigSize(width, height);
        renderGraph?.Resize();
        renderer?.Resize(width, height);
    }

    private void ApplyWindowHandleChange(nint windowHandle, int width, int height)
    {
        config.Set(ConfiguratorKeys.WindowHandle, windowHandle);
        UpdateConfigSize(width, height);
        renderGraph?.Resize();
        renderer?.SetWindowHandle(windowHandle, width, height);
    }

    private void UpdateConfigSize(int width, int height)
    {
        config.Set(ConfiguratorKeys.Width, width);
        config.Set(ConfiguratorKeys.Height, height);
    }

    private void ValidateEngine()
    {
        if (engine == null)
            throw new InvalidOperationException("RenderPlugin не инициализирован");
    }

    private void ValidateRenderService()
    {
        if (renderService == null)
            throw new InvalidOperationException("RenderPlugin не инициализирован");
    }

    private void ValidateRenderer()
    {
        if (renderer == null)
            throw new InvalidOperationException("RenderPlugin добавлен, но рендер не установлен");
    }

    private static void ValidateAdapter(IRenderAdapter adapter)
    {
        if (adapter == null)
            throw new InvalidOperationException("Адаптер не инициализирован");
    }

    private static void ValidateWindowHandle(nint windowHandle)
    {
        if (windowHandle == nint.Zero)
            throw new ArgumentException("WindowHandle не может быть Zero");
    }

    private static void ValidateSize(int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Размеры должны быть положительными");
    }
}