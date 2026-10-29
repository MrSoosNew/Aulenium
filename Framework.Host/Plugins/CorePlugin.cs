using Core.Host;

namespace Framework.Host.Plugins;

public class CorePlugin : PluginBase
{
    private IEngineConfigurator config;

    internal CorePlugin(List<Action<IEngineConfigurator>> configActions) : base(configActions)
    {

    }

    public override string Name => "Core";

    public override IReadOnlyCollection<string> RequiredServiceKeys => [];

    public override IReadOnlyCollection<string> ProvidedServiceKeys =>
    [
        ConfiguratorKeys.EntityDatabase.Key,
        ConfiguratorKeys.TextLoader.Key,
        ConfiguratorKeys.JsonLoader.Key,
        ConfiguratorKeys.ModelLoader.Key,
        ConfiguratorKeys.ImageLoader.Key,
        ConfiguratorKeys.ComponentNameMap.Key
    ];

    public override void Initialize(IEngineHost engine)
    {
        config = engine.Configurator;

        if (!config.Has(ConfiguratorKeys.EntityDatabase))
            throw new InvalidOperationException("Фабрика базы данных не зарегистрирована");

        if (!config.Has(ConfiguratorKeys.TextLoader))
            throw new InvalidOperationException("Текстовый загрузчик не зарегистрирован");

        if (!config.Has(ConfiguratorKeys.JsonLoader))
            throw new InvalidOperationException("JSON загрузчик не зарегистрирован");

        if (!config.Has(ConfiguratorKeys.ModelLoader))
            throw new InvalidOperationException("Загрузчик моделей не зарегистрирован");

        if (!config.Has(ConfiguratorKeys.ImageLoader))
            throw new InvalidOperationException("Загрузчик изображений не зарегистрирован");

        if (!config.Has(ConfiguratorKeys.ComponentNameMap))
            throw new InvalidOperationException("Реестр компонентов не зарегистрирован");
    }

    public override void Shutdown()
    {
        config = null;
    }
}