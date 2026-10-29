namespace Core.Host
{
    public interface IPluginBuilder
    {
        string PluginName { get; }
        IEnginePlugin Build();
    }

    public interface IPluginBuilder<T> : IPluginBuilder where T : IEnginePlugin
    {
        new T Build();
    }
}