using Core.Host;
using Framework.Host.Configurator;

namespace Framework.Host
{
    public class EngineHost(EngineConfigurator configurator, List<IEnginePlugin> plugins) : IEngineHost
    {
        public IEngineConfigurator Configurator => configurator;

        public T GetPlugin<T>() where T : class, IEnginePlugin
        {
            var plugin = plugins.OfType<T>().FirstOrDefault();
            return plugin ?? throw new InvalidOperationException($"Плагин {typeof(T).Name} не зарегистрирован");
        }

        public bool TryGetPlugin<T>(out T plugin) where T : class, IEnginePlugin
        {
            plugin = plugins.OfType<T>().FirstOrDefault();
            return plugin != null;
        }

        public void Dispose()
        {
            foreach (var plugin in plugins)
                plugin.Shutdown();
        }
    }
}