using Core.Host;
using Core.Resource;
using Core.Resource.Utilities;
using Engine.Resource;
using Framework.Host.Plugins;

namespace Framework.Host.PlaginBuilders;

public class ResourcePluginBuilder : PluginBuilderBase<ResourcePlugin>
{
    private readonly List<Action<ResourceRegistry, IEngineConfigurator>> providerRegistrations = [];

    private static readonly string KeyPrefix = "Resources.Path";

    public override string PluginName => "Resource";

    public ResourcePluginBuilder WithRootPath(string rootPath)
    {
        configActions.Add(cfg => cfg.Set(ConfiguratorKeys.ResourceRootPath, rootPath));
        return this;
    }

    public ResourcePluginBuilder WithPathFor<T>(string relativePath) where T : class, IResource
    {
        configActions.Add(cfg => cfg.Set($"{KeyPrefix}.{typeof(T).Name}", relativePath));
        return this;
    }

    public ResourcePluginBuilder WithProvider<T>(Func<string, IEngineConfigurator, IResourceProvider<T>> factory) where T : class, IResource
    {
        ArgumentNullException.ThrowIfNull(factory);

        providerRegistrations.Add((service, cfg) =>
        {
            string path = cfg.Get(ConfiguratorKeys.ResourceRootPath);
            string typeKey = $"{KeyPrefix}.{typeof(T).Name}";

            if (cfg.TryGet(typeKey, out string relativePath))
                path = PathUtils.Combine(path, relativePath);

            service.RegisterProvider(factory(path, cfg));
        });
        return this;
    }

    public override ResourcePlugin Build()
    {
        return new ResourcePlugin(providerRegistrations, configActions);
    }
}