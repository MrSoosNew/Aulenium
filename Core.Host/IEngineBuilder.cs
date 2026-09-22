namespace Core.Host
{
    public interface IEngineBuilder
    {
        IEngineBuilder AddPlugin(IEnginePlugin plugin);
        T GetPlugin<T>() where T : class, IEnginePlugin;
        bool TryGetPlugin<T>(out T plugin) where T : class, IEnginePlugin;
        IEngineBuilder ConfigureConfigurator(Action<IEngineConfigurator> configure);
        IEngineHost Build();
    }
}