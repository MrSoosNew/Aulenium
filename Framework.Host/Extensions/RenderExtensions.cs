using Core.Host;
using Core.Render;
using Core.Render.Frame;
using Core.Render.Graph;
using Engine.Render.Frame.CommandCollectors;
using Framework.Host.PlaginBuilders;
using Platform.Render.DirectX11;
using Platform.Render.DirectX11.Graph.Passes;

namespace Framework.Host.Extensions;

public static class RenderExtensions
{
    public static IEngineBuilder UseRenderPlugin(this IEngineBuilder builder, Action<RenderPluginBuilder> configure = null)
    {
        var pluginBuilder = new RenderPluginBuilder();
        configure?.Invoke(pluginBuilder);
        return builder.AddPluginBuilder(pluginBuilder);
    }

    public static IEngineBuilder WithDirectX11(this IEngineBuilder builder)
    {
        return builder.WithRenderPluginBuilder(b => b.WithRenderer(new D3D11Render()));
    }

    public static IEngineBuilder WithRenderer(this IEngineBuilder builder, IRender renderer)
    {
        return builder.WithRenderPluginBuilder(b => b.WithRenderer(renderer));
    }

    public static IEngineBuilder WithDefaultRenderGraph(this IEngineBuilder builder)
    {
        return builder.WithRenderPluginBuilder(b =>
        {
            b.WithPass(new BackgroundGradientPass());
            b.WithPass(new BackgroundPanoramaPass());
            b.WithPass(new GeometryPass());
            b.WithPass(new AmbientLightPass());
            b.WithPass(new PointLightPass());
            b.WithPass(new DirectionalLightPass());
            b.WithPass(new SpotLightPass());
            b.WithPass(new SpotShadowPass());
            b.WithPass(new PointShadowPass());
            b.WithPass(new DirectionalShadowPass());
            b.WithPass(new DebugPass());
        });
    }

    public static IEngineBuilder WithRenderPass(this IEngineBuilder builder, IGraphPass pass)
    {
        return builder.WithRenderPluginBuilder(b => b.WithPass(pass));
    }

    public static IEngineBuilder WithDefaultCollectors(this IEngineBuilder builder)
    {
        return builder.WithRenderPluginBuilder(b =>
        {
            b.WithCollector(new GeometryCollector());
            b.WithCollector(new CameraCollector());
            b.WithCollector(new BackgroundGradientCollector());
            b.WithCollector(new BackgroundPanoramaCollector());
            b.WithCollector(new PointLightCollector());
            b.WithCollector(new SpotLightCollector());
            b.WithCollector(new AmbientLightCollector());
            b.WithCollector(new DirectionalLightCollector());
            b.WithCollector(new ShadowCasterCollector());
            b.WithCollector(new DebugCollector());
        });
    }

    public static IEngineBuilder WithCommandCollector(this IEngineBuilder builder, IFrameCommandCollector collector)
    {
        return builder.WithRenderPluginBuilder(b => b.WithCollector(collector));
    }

    public static IEngineBuilder WithShaderCachePath(this IEngineBuilder builder, string path)
    {
        return builder.WithRenderPluginBuilder(b => b.WithShaderCachePath(path));
    }

    public static IEngineBuilder WithWindow(this IEngineBuilder builder, nint handle, int width, int height)
    {
        return builder.WithRenderPluginBuilder(b =>
        {
            b.WithWindowHandle(handle);
            b.WithWindowSize(width, height);
        });
    }

    public static IEngineBuilder WithVSync(this IEngineBuilder builder, bool enabled)
    {
        return builder.WithRenderPluginBuilder(b => b.WithVSync(enabled));
    }

    private static IEngineBuilder WithRenderPluginBuilder(this IEngineBuilder builder, Action<RenderPluginBuilder> configure)
    {
        if (!builder.TryGetPluginBuilder(out RenderPluginBuilder pluginBuilder))
            throw new InvalidOperationException("RenderPluginBuilder не добавлен");

        configure(pluginBuilder);
        return builder;
    }
}