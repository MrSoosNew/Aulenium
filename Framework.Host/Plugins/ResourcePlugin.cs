using Core.Host;
using Engine.Resource;

namespace Framework.Host.Plugins;

public class ResourcePlugin : PluginBase
{
    private readonly List<Action<ResourceRegistry, IEngineConfigurator>> providerRegistrations;
    private ResourceRegistry resourceRegistry;

    internal ResourcePlugin( 
        List<Action<ResourceRegistry, IEngineConfigurator>> providerRegistrations,
        List<Action<IEngineConfigurator>> configActions) : base(configActions)
    {
        this.providerRegistrations = providerRegistrations ?? throw new ArgumentNullException(nameof(providerRegistrations));
    }

    public override string Name => "Resource";

    public override IReadOnlyCollection<string> RequiredServiceKeys => [];

    public override IReadOnlyCollection<string> ProvidedServiceKeys =>
    [
        ConfiguratorKeys.ResourceRegistry.Key
    ];

    public override void Initialize(IEngineHost engine)
    {
        var config = engine.Configurator;

        resourceRegistry = new ResourceRegistry();

        foreach (var registration in providerRegistrations)
            registration(resourceRegistry, config);

        config.Set(ConfiguratorKeys.ResourceRegistry, resourceRegistry);
    }

    public override void Shutdown()
    {
        ValidateResourceService();

        resourceRegistry.Clear();
        resourceRegistry = null;
    }

    public void LoadAllResources()
    {
        ValidateResourceService();
        resourceRegistry.LoadAllResources();
    }

    private void ValidateResourceService()
    {
        if (resourceRegistry == null)
            throw new InvalidOperationException("ResourcePlugin не инициализирован");
    }
}