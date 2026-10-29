using Core.Resource;

namespace Engine.Resource.Providers
{
    public abstract class BaseResourceProvider<T>(string basePath) : IResourceProvider<T> where T : class, IResource
    {
        public string BasePath { get; } = basePath;

        protected readonly Dictionary<string, T> cache = [];

        protected abstract IEnumerable<string> ScanFiles();
        protected abstract T LoadFromSource(string key);

        public void LoadAllResources()
        {
            var keys = ScanFiles();

            foreach (var key in keys)
                TryLoadResource(key, out _);
        }

        public T LoadResource(string key)
        {
            if (!IsValidKey(key))
                return null;

            if (cache.TryGetValue(key, out var cached))
                return cached;

            var resource = LoadFromSource(key);

            if (resource != null)
                cache[key] = resource;

            return resource;
        }

        public bool TryLoadResource(string key, out T resource)
        {
            resource = null;

            if (!IsValidKey(key))
                return false;

            if (cache.TryGetValue(key, out resource))
                return true;

            try
            {
                resource = LoadResource(key);
                return resource != null;
            }
            catch
            {
                return false;
            }
        }

        public void AddResource(string key, T data)
        {
            if (!IsValidKey(key))
                return;

            cache.TryAdd(key, data);
        }

        public void UnloadResource(string key)
        {
            if (!IsValidKey(key))
                return;

            cache.Remove(key);
        }

        public bool TryUnloadResource(string key)
        {
            if (!IsValidKey(key))
                return false;

            return cache.Remove(key);
        }

        public bool HasResource(string key)
        {
            if (!IsValidKey(key))
                return false;

            return cache.ContainsKey(key);
        }

        public void UnloadResources() => cache.Clear();

        public IEnumerable<string> GetAllKeys() => cache.Keys;

        public IEnumerable<IResource> GetAllResources() => cache.Values;

        protected static bool IsValidKey(string key)
        {
            return !string.IsNullOrWhiteSpace(key);
        }
    }
}
