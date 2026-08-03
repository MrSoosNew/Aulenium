using Core.Render;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Resources;

namespace Framework.Render
{
    public class RenderManagerBuilder
    {
        private readonly RenderOptions options = new();
        private readonly List<IGraphPass> passes = new();
        private readonly List<IFrameCommandCollector> collectors = new();

        private IRender renderer;

        public RenderManagerBuilder ConfigureOptions(Action<RenderOptions> configure)
        {
            configure?.Invoke(options);

            return this;
        }

        public RenderManagerBuilder UseRenderer(IRender rendererInstance)
        {
            renderer = rendererInstance ?? throw new ArgumentNullException(nameof(rendererInstance));

            return this;
        }

        public RenderManagerBuilder AddPass(IGraphPass pass)
        {
            if (pass != null) passes.Add(pass);

            return this;
        }

        public RenderManagerBuilder AddCollector(IFrameCommandCollector collector)
        {
            if (collector != null) collectors.Add(collector);

            return this;
        }

        public IRenderManager Build(IResourceService resourceService)
        {
            if (renderer == null)
            {
                throw new InvalidOperationException("Графический бэкенд не был задан! Вызовите UseDirectX11() или передайте IRenderer в UseRenderer().");
            }

            return new RenderManager(
                renderer,
                resourceService,
                options,
                passes,
                collectors
            );
        }
    }
}