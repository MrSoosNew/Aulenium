using Core.Resources;
using Engine.Events;
using System.Collections.Concurrent;

namespace Engine.Resources
{
    public class ResourceService : IResourceService
    {
        private readonly ConcurrentDictionary<Type, object> providers = new();

        public ResourceService()
        {
            SystemEventService.Instance.Message($"ResourceService создан", EventCategory.Resources, "ResourceService.ctor");
        }

        public void RegisterProvider<T>(IResourceProvider<T> provider) where T : class, IResource
        {
            ArgumentNullException.ThrowIfNull(provider);

            providers[typeof(T)] = provider;

            SystemEventService.Instance.Message($"Добавлен провайдер ресурсов '{provider.GetType().Name}'", EventCategory.Resources, "ResourceService.RegisterProvider");
        }

        public void AddResource<T>(string key, T data) where T : class, IResource
        {
            if (string.IsNullOrEmpty(key)) 
                return;

            if (HasResource<T>(key)) 
                return;

            var provider = GetProvider<T>();

            provider.AddResource(key, data);
        }

        public T GetResource<T>(string key) where T : class, IResource
        {
            if (string.IsNullOrEmpty(key))
                return null;

            var provider = GetProvider<T>();

            return provider.LoadResource(key);
        }

        public bool HasResource<T>(string key) where T : class, IResource
        {
            if (string.IsNullOrEmpty(key))
                return false;

            var provider = GetProvider<T>();

            return provider.HasResource(key);
        }

        public bool TryGetResource<T>(string key, out T resource) where T : class, IResource
        {
            resource = null;

            if (string.IsNullOrEmpty(key))
                return false;

            var provider = GetProvider<T>();

            return provider.TryLoadResource(key, out resource);
        }


        public void UnloadResource<T>(string key) where T : class, IResource
        {
            if (string.IsNullOrEmpty(key)) 
                return;

            var provider = GetProvider<T>();
            provider.UnloadResource(key);
        }

        public void UnloadProviders()
        {
            foreach (var provider in providers.Values)
            {
                if (provider is not IResourceProvider resourceProvider)
                    continue;

                resourceProvider.UnloadResources();
            }
        }

        public void Dispose()
        {
            UnloadProviders();
            providers.Clear();
        }

        private IResourceProvider<T> GetProvider<T>() where T : class, IResource
        {
            if (!providers.TryGetValue(typeof(T), out var provider))
                return null;

            return (IResourceProvider<T>)provider;
        }
    }
}