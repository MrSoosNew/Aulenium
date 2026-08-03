namespace Core.Resources
{
    public interface IResourceManager : IDisposable
    {
        public IResourceService ResourceService { get; }
        public void RegisterProvider<T>(IResourceProvider<T> provider) where T : class, IResource;
        public void UnloadAll();
    }
}