using Core.Host;

namespace Framework.Host.PlaginBuilders;

public abstract class PluginBuilderBase<T> : IPluginBuilder<T> where T : IEnginePlugin
{
    protected readonly List<Action<IEngineConfigurator>> configActions = [];

    public abstract string PluginName { get; }

    public PluginBuilderBase<T> WithConfig(Action<IEngineConfigurator> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        configActions.Add(configure);
        return this;
    }

    public abstract T Build();

    IEnginePlugin IPluginBuilder.Build() => Build();
}