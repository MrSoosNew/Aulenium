using Core.Host;
using Framework.Host.Configurator;
using Framework.Host.Plugins.Sorter;

namespace Framework.Host
{
    public class EngineBuilder : IEngineBuilder
    {
        private readonly List<IEnginePlugin> plugins = [];
        private readonly EngineConfigurator configurator = new();

        public EngineConfigurator Configurator => configurator;

        public IEngineBuilder AddPlugin(IEnginePlugin plugin)
        {
            ArgumentNullException.ThrowIfNull(plugin);

            if (plugins.Any(p => p.Name == plugin.Name))
                throw new InvalidOperationException($"Плагин '{plugin.Name}' уже добавлен");

            plugins.Add(plugin);
            return this;
        }

        public T GetPlugin<T>() where T : class, IEnginePlugin
        {
            var plugin = plugins.OfType<T>().FirstOrDefault();
            return plugin ?? throw new InvalidOperationException($"Плагин {typeof(T).Name} не добавлен");
        }

        public bool TryGetPlugin<T>(out T plugin) where T : class, IEnginePlugin
        {
            plugin = plugins.OfType<T>().FirstOrDefault();
            return plugin != null;
        }

        public IEngineBuilder ConfigureConfigurator(Action<IEngineConfigurator> configure)
        {
            configure?.Invoke(configurator);
            return this;
        }

        public IEngineHost Build()
        {
            ValidateDependencies(plugins);

            var sortedPlugins = SortPlugins(plugins);

            ConfigurePlugins(sortedPlugins);

            var engine = new EngineHost(configurator, sortedPlugins);

            InitializePlugins(sortedPlugins, engine);

            return engine;
        }

        private static void ValidateDependencies(List<IEnginePlugin> plugins)
        {
            var providedKeys = new HashSet<string>();

            foreach (var plugin in plugins)
            {
                foreach (var key in plugin.ProvidedServiceKeys)
                    providedKeys.Add(key);
            }

            foreach (var plugin in plugins)
            {
                foreach (var key in plugin.RequiredServiceKeys)
                {
                    if (!providedKeys.Contains(key))
                    {
                        throw new InvalidOperationException(
                            $"Плагин '{plugin.Name}' требует сервис с ключом '{key}', " +
                            $"но он не зарегистрирован. Добавьте соответствующий плагин.");
                    }
                }
            }
        }

        private void ValidateProvidedServices(IEnginePlugin plugin)
        {
            foreach (var key in plugin.ProvidedServiceKeys)
            {
                if (!configurator.Has(key))
                {
                    throw new InvalidOperationException(
                        $"Плагин '{plugin.Name}' объявил сервис с ключом '{key}', " +
                        $"но не записал его в конфигуратор в методе Initialize");
                }
            }
        }

        private void ConfigurePlugins(List<IEnginePlugin> plugins)
        {
            foreach (var plugin in plugins)
            {
                try
                {
                    plugin.Configure(configurator);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Плагин '{plugin.Name}' вызвал ошибку конфигурации: {ex.Message}", ex);
                }
            }
        }

        private void InitializePlugins(List<IEnginePlugin> plugins, IEngineHost engine)
        {
            foreach (var plugin in plugins)
            {
                try
                {
                    plugin.Initialize(engine);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Плагин '{plugin.Name}' вызвал ошибку инициализации: {ex.Message}", ex);
                }

                ValidateProvidedServices(plugin);
            }
        }

        private static List<IEnginePlugin> SortPlugins(List<IEnginePlugin> plugins)
        {
            try
            {
                return PluginSorter.Sort(plugins);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException($"Ошибка при сортировке плагинов: {ex.Message}", ex);
            }
        }
    }
}