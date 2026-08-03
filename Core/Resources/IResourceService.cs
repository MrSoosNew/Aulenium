namespace Core.Resources
{
    public interface IResourceService : IDisposable
    {
        public void RegisterProvider<T>(IResourceProvider<T> provider) where T : class, IResource;
        public void AddResource<T>(string key, T data) where T : class, IResource;
        public T GetResource<T>(string key) where T : class, IResource;
        public bool HasResource<T>(string key) where T : class, IResource;
        public bool TryGetResource<T>(string key, out T resource) where T : class, IResource;
        public void UnloadResource<T>(string key) where T : class, IResource;
        public void UnloadProviders();
    }
}