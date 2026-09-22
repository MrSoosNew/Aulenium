namespace Core.Resources
{
    public interface IResourceProvider
    {
        public void UnloadResources();
    }

    public interface IResourceProvider<T> : IResourceProvider where T : class, IResource
    {
        public T LoadResource(string key);
        public bool TryLoadResource(string key, out T resource);
        public void AddResource(string  key, T data);
        public void UnloadResource(string key);
        public bool HasResource(string key);
    }

    public interface ISaveableResourceProvider<T> : IResourceProvider<T> where T : class, IResource
    {
        void SaveResource(string key, T resource);
        bool TrySaveResource(string key, T resource);
    }
}