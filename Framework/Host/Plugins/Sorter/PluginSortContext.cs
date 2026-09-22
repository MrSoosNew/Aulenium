using Core.Host;

namespace Framework.Host.Plugins.Sorter
{
    public class PluginSortContext(IReadOnlyList<IEnginePlugin> plugins)
    {
        private readonly Dictionary<string, List<IEnginePlugin>> providers = [];
        private readonly HashSet<IEnginePlugin> visiting = [];
        private readonly HashSet<IEnginePlugin> visited = [];
        private readonly List<IEnginePlugin> sorted = [];

        public List<IEnginePlugin> Execute()
        {
            if (plugins == null)
                return [];

            BuildProviderIndex();

            foreach (var plugin in plugins)
                VisitPlugin(plugin);

            return sorted;
        }

        private void BuildProviderIndex()
        {
            foreach (var plugin in plugins)
            {
                foreach (var key in plugin.ProvidedServiceKeys)
                {
                    if (!providers.TryGetValue(key, out var providerList))
                    {
                        providerList = [];
                        providers[key] = providerList;
                    }
                    providerList.Add(plugin);
                }
            }
        }

        private void VisitPlugin(IEnginePlugin plugin)
        {
            if (visited.Contains(plugin))
                return;

            if (visiting.Contains(plugin))
                throw new InvalidOperationException($"Обнаружена циклическая зависимость! Плагин '{plugin.Name}' участвует в петле зависимостей");

            visiting.Add(plugin);

            foreach (var requiredKey in plugin.RequiredServiceKeys)
            {
                if (providers.TryGetValue(requiredKey, out var providerPlugins))
                {
                    foreach (var provider in providerPlugins)
                    {
                        if (provider != plugin)
                            VisitPlugin(provider);
                    }
                }
            }

            visiting.Remove(plugin);
            visited.Add(plugin);
            sorted.Add(plugin);
        }
    }
}