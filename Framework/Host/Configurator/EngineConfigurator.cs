using Core.Host;

namespace Framework.Host.Configurator
{
    public class EngineConfigurator : IEngineConfigurator
    {
        private readonly Dictionary<string, object> values = new(StringComparer.OrdinalIgnoreCase);

        public IReadOnlyCollection<string> Keys => values.Keys;

        public void Set<TValue>(string key, TValue value)
        {
            ArgumentNullException.ThrowIfNull(key);
            values[key] = value;
        }

        public TValue Get<TValue>(string key)
        {
            if (!TryGet<TValue>(key, out var value))
                throw new InvalidOperationException($"Параметр '{key}' не найден в конфигураторе");

            return value;
        }

        public TValue Get<TValue>(string key, TValue defaultValue)
        {
            return TryGet<TValue>(key, out var value) ? value : defaultValue;
        }

        public bool TryGet<TValue>(string key, out TValue value)
        {
            if (values.TryGetValue(key, out var obj) && obj is TValue typedValue)
            {
                value = typedValue;
                return true;
            }

            value = default;
            return false;
        }

        public bool Has(string key)
        {
            return values.ContainsKey(key);
        }

        public void Remove(string key)
        {
            ArgumentNullException.ThrowIfNull(key);
            values.Remove(key);
        }

        public void Set<TValue>(ConfiguratorKey<TValue> key, TValue value)
        {
            Set(key.Key, value);
        }

        public TValue Get<TValue>(ConfiguratorKey<TValue> key)
        {
            return Get<TValue>(key.Key);
        }

        public TValue Get<TValue>(ConfiguratorKey<TValue> key, TValue defaultValue)
        {
            return Get(key.Key, defaultValue);
        }

        public TValue GetOrAdd<TValue>(ConfiguratorKey<TValue> key, Func<TValue> factory)
        {
            if (TryGet(key, out var value))
                return value;

            var newValue = factory();
            Set(key, newValue);
            return newValue;
        }

        public bool TryGet<TValue>(ConfiguratorKey<TValue> key, out TValue value)
        {
            return TryGet(key.Key, out value);
        }

        public bool Has<TValue>(ConfiguratorKey<TValue> key)
        {
            return Has(key.Key);
        }

        public void Remove<TValue>(ConfiguratorKey<TValue> key)
        {
            Remove(key.Key);
        }
    }
}