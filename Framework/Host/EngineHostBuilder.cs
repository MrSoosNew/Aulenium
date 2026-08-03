using Core.Host;
using Framework.ECS.Worlds;
using Framework.Render;
using Framework.Resources;

namespace Framework.Host
{
    public class EngineHostBuilder
    {
        private readonly RenderManagerBuilder renderBuilder = new();
        private readonly ResourceManagerBuilder resourceBuilder = new();
        private readonly WorldManagerBuilder worldBuilder = new();

        public EngineHostBuilder ConfigureResources(Action<ResourceManagerBuilder> configure)
        {
            configure?.Invoke(resourceBuilder);

            return this;
        }

        public EngineHostBuilder ConfigureRender(Action<RenderManagerBuilder> configure)
        {
            configure?.Invoke(renderBuilder);

            return this;
        }

        public EngineHostBuilder ConfigureWorld(Action<WorldManagerBuilder> configure)
        {
            configure?.Invoke(worldBuilder);

            return this;
        }

        public IEngineHost Build()
        {
            var resourceManager = resourceBuilder.Build();
            var renderManager = renderBuilder.Build(resourceManager.ResourceService);
            var worldManager = worldBuilder.Build();

            return new EngineHost(resourceManager, renderManager, worldManager);
        }
    }
}