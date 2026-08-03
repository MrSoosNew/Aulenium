using Core.Resources;
using Engine.Events;

namespace Framework.Resources
{
    public class ResourceManager : IResourceManager
    {
        private readonly IResourceService resourceService;
        private readonly ResourceOptions options;

        public IResourceService ResourceService => resourceService;
        public ResourceOptions Options => options;

        internal ResourceManager(IResourceService resourceService, ResourceOptions options)
        {
            this.resourceService = resourceService;
            this.options = options;

            SystemEventService.Instance.Message("ResourceManager успешно инициализирован", EventCategory.Resources, "ResourceManager.ctor");
        }

        public void RegisterProvider<T>(IResourceProvider<T> provider) where T : class, IResource
        {
            resourceService.RegisterProvider(provider);
        }

        public void UnloadAll()
        {
            resourceService.UnloadProviders();
        }

        public void Dispose()
        {
            resourceService?.Dispose();
            SystemEventService.Instance.Message("ResourceManager уничтожен", EventCategory.Resources, "ResourceManager.Dispose");
        }
    }
}