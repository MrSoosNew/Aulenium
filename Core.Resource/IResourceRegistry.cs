namespace Core.Resource
{
    public interface IResourceRegistry
    {
        public void RegisterProvider<T>(IResourceProvider<T> provider) where T : class, IResource;
        public void LoadAllResources();
        public void AddResource<T>(string key, T data) where T : class, IResource;
        public T GetResource<T>(string key) where T : class, IResource;
        public bool TryGetResource<T>(string key, out T resource) where T : class, IResource;
        public void SaveResource<T>(string key, T resource) where T : class, IResource;
        public bool TrySaveResource<T>(string key, T resource) where T : class, IResource;
        public bool HasResource<T>(string key) where T : class, IResource;
        public void UnloadResource<T>(string key) where T : class, IResource;
        public bool TryUnloadResource<T>(string key) where T : class, IResource;
        public void DeleteResource<T>(string key) where T : class, IResource;
        public bool TryDeleteResource<T>(string key) where T : class, IResource;
        public void UnloadProviders();
        public IEnumerable<IResource> GetAllResources();
        public IEnumerable<string> GetAllResourceKeys<T>() where T : class, IResource;
        public IEnumerable<Type> GetRegisteredTypes();
        public void Clear();
    }
}