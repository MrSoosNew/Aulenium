using Core.Host;

namespace Framework.Host.Plugins.Sorter
{
    public static class PluginSorter
    {
        public static List<IEnginePlugin> Sort(IReadOnlyList<IEnginePlugin> plugins)
        {
            if (plugins == null || plugins.Count == 0)
                return [];

            var context = new PluginSortContext(plugins);
            return context.Execute();
        }
    }
}