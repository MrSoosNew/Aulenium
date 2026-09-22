namespace Core.Host
{
    public interface IEngineConfigurator
    {
        IReadOnlyCollection<string> Keys { get; }

        void Set<T>(ConfiguratorKey<T> key, T value);
        void Set<T>(string key, T value);

        T Get<T>(ConfiguratorKey<T> key);
        T Get<T>(ConfiguratorKey<T> key, T defaultValue);
        T Get<T>(string key);
        T Get<T>(string key, T defaultValue);

        bool TryGet<T>(ConfiguratorKey<T> key, out T value);
        bool TryGet<T>(string key, out T value);

        bool Has<T>(ConfiguratorKey<T> key);
        bool Has(string key);

        void Remove<T>(ConfiguratorKey<T> key);
        void Remove(string key);

        T GetOrAdd<T>(ConfiguratorKey<T> key, Func<T> factory);
    }
}