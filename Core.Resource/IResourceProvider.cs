namespace Core.Resource
{
    public interface IResourceProvider
    {
        public string BasePath { get; }
        public void UnloadResources();
        public void UnloadResource(string key);
        public bool TryUnloadResource(string key);
        public bool HasResource(string key);
        public IEnumerable<string> GetAllKeys();
        public void LoadAllResources();
        public IEnumerable<IResource> GetAllResources();
    }

    public interface IResourceProvider<T> : IResourceProvider where T : class, IResource
    {
        public T LoadResource(string key);
        public bool TryLoadResource(string key, out T resource);
        public void AddResource(string  key, T data);
    }

    public interface ISaveableResourceProvider<T> : IResourceProvider<T> where T : class, IResource
    {
        public void SaveResource(string key, T resource);
        public bool TrySaveResource(string key, T resource);
    }

    public interface IRemovableResourceProvider<T> : IResourceProvider<T> where T : class, IResource
    {
        void DeleteResource(string key);
        bool TryDeleteResource(string key);
    }
}