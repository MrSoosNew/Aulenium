using Core.Resource;
using System.Collections.Concurrent;

namespace Engine.Resource
{
    public class ResourceRegistry : IResourceRegistry
    {
        private readonly ConcurrentDictionary<Type, object> providers = new();

        public void RegisterProvider<T>(IResourceProvider<T> provider) where T : class, IResource
        {
            ArgumentNullException.ThrowIfNull(provider);

            providers[typeof(T)] = provider;
        }

        public void LoadAllResources()
        {
            foreach (var provider in providers.Values)
            {
                if (provider is IResourceProvider resourceProvider)
                {
                    resourceProvider.UnloadResources();
                    resourceProvider.LoadAllResources();
                }
            }
        }

        public void AddResource<T>(string key, T data) where T : class, IResource
        {
            if (!IsValidKey(key))
                return;

            if (HasResource<T>(key))
                return;

            if (TryGetProvider<T>(out var provider))
                provider.AddResource(key, data);
        }

        public T GetResource<T>(string key) where T : class, IResource
        {
            if (!IsValidKey(key))
                return null;

            if (!TryGetProvider<T>(out var provider))
                return null;

            return provider.LoadResource(key);
        }

        public bool TryGetResource<T>(string key, out T resource) where T : class, IResource
        {
            resource = null;

            if (!IsValidKey(key))
                return false;

            if (!TryGetProvider<T>(out var provider))
                return false;

            return provider.TryLoadResource(key, out resource);
        }

        public void SaveResource<T>(string key, T resource) where T : class, IResource
        {
            if (!IsValidKey(key))
                return;

            var provider = GetProvider<T>();

            if (provider is not ISaveableResourceProvider<T> saveable)
                throw new InvalidOperationException($"Провайдер '{provider.GetType().Name}' не поддерживает сохранение ресурсов типа '{typeof(T).Name}'");

            saveable.SaveResource(key, resource);
        }

        public bool TrySaveResource<T>(string key, T resource) where T : class, IResource
        {
            if (!IsValidKey(key))
                return false;

            if (!TryGetProvider<T>(out var provider))
                return false;

            if (provider is not ISaveableResourceProvider<T> saveable)
                return false;

            return saveable.TrySaveResource(key, resource);
        }

        public bool HasResource<T>(string key) where T : class, IResource
        {
            if (!IsValidKey(key))
                return false;

            if (!TryGetProvider<T>(out var provider))
                return false;

            return provider.HasResource(key);
        }

        public void UnloadResource<T>(string key) where T : class, IResource
        {
            if (!IsValidKey(key))
                return;

            if (TryGetProvider<T>(out var provider))
                provider.UnloadResource(key);
        }

        public bool TryUnloadResource<T>(string key) where T : class, IResource
        {
            if (!IsValidKey(key))
                return false;

            if (!TryGetProvider<T>(out var provider))
                return false;

            return provider.TryUnloadResource(key);
        }

        public void DeleteResource<T>(string key) where T : class, IResource
        {
            if (!IsValidKey(key))
                return;

            var provider = GetProvider<T>();

            if (provider is not IRemovableResourceProvider<T> removable)
                throw new InvalidOperationException($"Провайдер '{provider.GetType().Name}' не поддерживает удаление ресурсов типа '{typeof(T).Name}'");

            removable.DeleteResource(key);
        }

        public bool TryDeleteResource<T>(string key) where T : class, IResource
        {
            if (!IsValidKey(key))
                return false;

            if (!TryGetProvider<T>(out var provider))
                return false;

            if (provider is not IRemovableResourceProvider<T> removable)
                return false;

            return removable.TryDeleteResource(key);
        }

        public void UnloadProviders()
        {
            foreach (var provider in providers.Values)
            {
                if (provider is IResourceProvider resourceProvider)
                    resourceProvider.UnloadResources();
            }
        }

        public IEnumerable<string> GetAllResourceKeys<T>() where T : class, IResource
        {
            var provider = GetProvider<T>();
            return provider.GetAllKeys();
        }

        public IEnumerable<IResource> GetAllResources()
        {
            var result = new List<IResource>();

            foreach (var provider in providers.Values)
            {
                if (provider is not IResourceProvider resourceProvider)
                    continue;

                result.AddRange(resourceProvider.GetAllResources());
            }

            return result;
        }

        public IEnumerable<Type> GetRegisteredTypes()
        {
            return providers.Keys;
        }

        public void Clear()
        {
            UnloadProviders();
            providers.Clear();
        }

        private IResourceProvider<T> GetProvider<T>() where T : class, IResource
        {
            if (!providers.TryGetValue(typeof(T), out var provider))
                throw new InvalidOperationException($"Провайдер для типа '{typeof(T).Name}' не зарегистрирован");

            return (IResourceProvider<T>)provider;
        }

        private bool TryGetProvider<T>(out IResourceProvider<T> provider) where T : class, IResource
        {
            provider = null;

            if (!providers.TryGetValue(typeof(T), out var providerObj))
                return false;

            provider = (IResourceProvider<T>)providerObj;
            return true;
        }

        private static bool IsValidKey(string key)
        {
            return !string.IsNullOrWhiteSpace(key);
        }
    }
}