using Core.Host;

namespace Framework.Host.Plugins;

public abstract class PluginBase : IEnginePlugin
{
    protected readonly List<Action<IEngineConfigurator>> configActions;

    protected PluginBase(List<Action<IEngineConfigurator>> configActions)
    {
        this.configActions = configActions ?? throw new ArgumentNullException(nameof(configActions));
    }

    public abstract string Name { get; }

    public abstract IReadOnlyCollection<string> RequiredServiceKeys { get; }

    public abstract IReadOnlyCollection<string> ProvidedServiceKeys { get; }

    public virtual void Configure(IEngineConfigurator config)
    {
        foreach (var action in configActions)
            action(config);
    }

    public abstract void Initialize(IEngineHost engine);

    public abstract void Shutdown();
}