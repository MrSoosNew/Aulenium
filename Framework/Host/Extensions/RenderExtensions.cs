using Core.Host;
using Core.Render;
using Core.Render.Frame;
using Core.Render.Graph;
using Engine.Render.Frame.CommandCollectors;
using Framework.Host.Plugins;
using Infrastructure.Render.DirectX11;
using Infrastructure.Render.DirectX11.Graph.Passes;

namespace Framework.Host.Extensions
{
    public static class RenderExtensions
    {
        public static IEngineBuilder UseRenderPlugin(this IEngineBuilder builder, Action<RenderPlugin> configure = null)
        {
            var plugin = new RenderPlugin();
            configure?.Invoke(plugin);
            return builder.AddPlugin(plugin);
        }

        public static IEngineBuilder WithDirectX11(this IEngineBuilder builder)
        {
            return builder.WithRenderPlugin(plugin => plugin.SetRenderer(new D3D11Render()));
        }

        public static IEngineBuilder WithRenderer(this IEngineBuilder builder, IRender renderer)
        {
            return builder.WithRenderPlugin(plugin => plugin.SetRenderer(renderer));
        }

        public static IEngineBuilder WithDefaultRenderGraph(this IEngineBuilder builder)
        {
            return builder.WithRenderPlugin(plugin =>
            {
                WithRenderPass(builder, new GeometryPass());
                WithRenderPass(builder, new BackgroundGradientPass());
                WithRenderPass(builder, new BackgroundPanoramaPass());
                WithRenderPass(builder, new AmbientLightPass());
                WithRenderPass(builder, new PointLightPass());
                WithRenderPass(builder, new DirectionalLightPass());
                WithRenderPass(builder, new SpotLightPass());
                WithRenderPass(builder, new SpotShadowPass());
                WithRenderPass(builder, new PointShadowPass());
                WithRenderPass(builder, new DirectionalShadowPass());
                WithRenderPass(builder, new DebugPass());
            });
        }

        public static IEngineBuilder WithRenderPass(this IEngineBuilder builder, IGraphPass pass)
        {
            return builder.WithRenderPlugin(plugin =>
            {
                plugin.AddPass(pass);
            });
        }

        public static IEngineBuilder WithDefaultCollectors(this IEngineBuilder builder)
        {
            return builder.WithRenderPlugin(plugin =>
            {
                WithCommandCollector(builder, new GeometryCollector());
                WithCommandCollector(builder, new BackgroundGradientCollector());
                WithCommandCollector(builder, new BackgroundPanoramaCollector());
                WithCommandCollector(builder, new PointLightCollector());
                WithCommandCollector(builder, new SpotLightCollector());
                WithCommandCollector(builder, new AmbientLightCollector());
                WithCommandCollector(builder, new DirectionalLightCollector());
                WithCommandCollector(builder, new ShadowCasterCollector());
                WithCommandCollector(builder, new DebugCollector());
            });
        }

        public static IEngineBuilder WithCommandCollector(this IEngineBuilder builder, IFrameCommandCollector collector)
        {
            return builder.WithRenderPlugin(plugin =>
            {
                plugin.AddCollector(collector);
            });
        }

        public static IEngineBuilder WithShaderCachePath(this IEngineBuilder builder, string path)
        {
            return builder.WithRenderPlugin(plugin => plugin.SetShaderCachePath(path));
        }

        public static IEngineBuilder WithWindow(this IEngineBuilder builder, nint handle, int width, int height)
        {
            return builder.WithRenderPlugin(plugin =>
            {
                plugin.SetWindowHandle(handle);
                plugin.SetWindowSize(width, height);
            });
        }

        public static IEngineBuilder WithVSync(this IEngineBuilder builder, bool enabled)
        {
            return builder.WithRenderPlugin(plugin => plugin.SetVSync(enabled));
        }

        private static IEngineBuilder WithRenderPlugin(this IEngineBuilder builder, Action<RenderPlugin> configure)
        {
            if (!builder.TryGetPlugin(out RenderPlugin plugin))
                throw new InvalidOperationException(
                    "RenderPlugin не добавлен");

            configure(plugin);
            return builder;
        }
    }
}