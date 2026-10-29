using Core.Render;
using Core.Render.Device;
using Core.Render.Frame;
using Core.Render.Graph;
using Framework.Host.Plugins;

namespace Framework.Host.PlaginBuilders;

public class RenderPluginBuilder : PluginBuilderBase<RenderPlugin>
{
    private IRender renderer;
    private readonly List<IGraphPass> passes = [];
    private readonly List<IFrameCommandCollector> collectors = [];

    public override string PluginName => "Render";

    public RenderPluginBuilder WithRenderer(IRender renderer)
    {
        this.renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
        return this;
    }

    public RenderPluginBuilder WithWindowHandle(nint handle)
    {
        configActions.Add(cfg => cfg.Set(ConfiguratorKeys.WindowHandle, handle));
        return this;
    }

    public RenderPluginBuilder WithWindowSize(int width, int height)
    {
        configActions.Add(cfg =>
        {
            cfg.Set(ConfiguratorKeys.Width, width);
            cfg.Set(ConfiguratorKeys.Height, height);
        });
        return this;
    }

    public RenderPluginBuilder WithShaderCachePath(string path)
    {
        configActions.Add(cfg => cfg.Set(ConfiguratorKeys.ShaderCachePath, path));
        return this;
    }

    public RenderPluginBuilder WithVSync(bool enabled)
    {
        configActions.Add(cfg => cfg.Set(ConfiguratorKeys.VSync, enabled));
        return this;
    }

    public RenderPluginBuilder WithAdapter(IRenderAdapter adapter)
    {
        configActions.Add(cfg => cfg.Set(ConfiguratorKeys.Adapter, adapter));
        return this;
    }

    public RenderPluginBuilder WithPass(IGraphPass pass)
    {
        ArgumentNullException.ThrowIfNull(pass);
        passes.Add(pass);
        return this;
    }

    public RenderPluginBuilder WithCollector(IFrameCommandCollector collector)
    {
        ArgumentNullException.ThrowIfNull(collector);
        collectors.Add(collector);
        return this;
    }

    public override RenderPlugin Build()
    {
        if (renderer == null)
            throw new InvalidOperationException("Рендерер не установлен");

        return new RenderPlugin(renderer, passes, collectors, configActions);
    }
}