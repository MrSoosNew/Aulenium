namespace Core.Host
{
    public interface IEngineBuilder
    {
        IEngineBuilder AddPluginBuilder(IPluginBuilder builder);
        T GetPluginBuilder<T>() where T : class, IPluginBuilder;
        bool TryGetPluginBuilder<T>(out T builder) where T : class, IPluginBuilder;
        IEngineBuilder ConfigureConfigurator(Action<IEngineConfigurator> configure);
        IEngineHost Build();
    }
}