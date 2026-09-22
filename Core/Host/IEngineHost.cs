namespace Core.Host
{
    public interface IEngineHost : IDisposable
    {
        IEngineConfigurator Configurator { get; }

        T GetPlugin<T>() where T : class, IEnginePlugin;
        bool TryGetPlugin<T>(out T plugin) where T : class, IEnginePlugin;
    }
}