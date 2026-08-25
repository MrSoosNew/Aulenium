using Engine.Render.Frame.CommandCollectors;
using Infrastructure.Render.DirectX11.Graph.Passes;

namespace Framework.Render.Extensions
{
    public static class RenderExtensions
    {
        public static RenderManagerBuilder UseDefaultCollectors(this RenderManagerBuilder builder)
        {
            return builder
                .AddCollector(new GeometryCollector())
                .AddCollector(new BackgroundGradientCollector())
                .AddCollector(new BackgroundPanoramaCollector())
                .AddCollector(new PointLightCollector())
                .AddCollector(new SpotLightCollector())
                .AddCollector(new AmbientLightCollector())
                .AddCollector(new DirectionalLightCollector())
                .AddCollector(new ShadowCasterCollector())
                .AddCollector(new DebugCollector());
        }

        public static RenderManagerBuilder UseDefaultRenderGraph(this RenderManagerBuilder builder)
        {
            return builder
                .AddPass(new GeometryGraphPass())
                .AddPass(new BackgroundGradientGraphPass())
                .AddPass(new BackgroundPanoramaGraphPass())
                .AddPass(new AmbientLightGraphPass())
                .AddPass(new PointLightGraphPass())
                .AddPass(new DirectionalLightGraphPass())
                .AddPass(new SpotLightGraphPass())
                .AddPass(new SpotShadowPass())
                .AddPass(new PointShadowPass())
                .AddPass(new DebugGraphPass());
        }
    }
}