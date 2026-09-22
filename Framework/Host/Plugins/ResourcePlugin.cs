using Core.Host;
using Core.Resources;
using Engine.Resources;

namespace Framework.Host.Plugins
{
    public class ResourcePlugin : IEnginePlugin
    {
        private readonly List<Action<IEngineConfigurator>> configActions = [];
        private readonly List<Action<ResourceService, IEngineConfigurator>> providerRegistrations = [];
        private ResourceService resourceService;

        public string Name => "Resource";

        public IReadOnlyCollection<string> RequiredServiceKeys => [];

        public IReadOnlyCollection<string> ProvidedServiceKeys =>
        [
            ConfiguratorKeys.ResourceService.Key
        ];

        public ResourcePlugin SetRootPath(string rootPath)
        {
            configActions.Add(cfg => cfg.Set(ConfiguratorKeys.ResourceRootPath, rootPath));
            return this;
        }

        public ResourcePlugin SetPathFor<T>(string relativePath) where T : class, IResource
        {
            configActions.Add(cfg => cfg.Set($"Resources.Path.{typeof(T).Name}", relativePath));
            return this;
        }

        public ResourcePlugin AddProvider<T>(Func<string, IEngineConfigurator, IResourceProvider<T>> factory) where T : class, IResource
        {
            providerRegistrations.Add((service, cfg) =>
            {
                string path = cfg.Get(ConfiguratorKeys.ResourceRootPath);
                string typeKey = $"Resources.Path.{typeof(T).Name}";

                if (cfg.TryGet(typeKey, out string relativePath))
                    path = Path.Combine(path, relativePath);

                service.RegisterProvider(factory(path, cfg));
            });
            return this;
        }

        public void Configure(IEngineConfigurator config)
        {
            foreach (var action in configActions)
                action(config);
        }

        public void Initialize(IEngineHost engine)
        {
            var config = engine.Configurator;

            resourceService = new ResourceService();

            foreach (var registration in providerRegistrations)
                registration(resourceService, config);

            config.Set(ConfiguratorKeys.ResourceService, resourceService);
        }

        public void Shutdown()
        {
            resourceService?.Clear();
            resourceService = null;
        }
    }
}