using Core.Resources;
using Engine.Resources;

namespace Framework.Resources
{
    public class ResourceManagerBuilder
    {
        private readonly ResourceOptions options = new();
        private readonly List<Action<ResourceService, ResourceOptions>> providerConfigurators = new();

        public ResourceManagerBuilder SetRootPath(string rootPath)
        {
            options.RootPath = rootPath;
            return this;
        }

        public ResourceManagerBuilder SetPathFor<T>(string relativePath) where T : class, IResource
        {
            options.SetPath<T>(relativePath);
            return this;
        }

        public ResourceManagerBuilder AddProvider<T>(IResourceProvider<T> provider) where T : class, IResource
        {
            providerConfigurators.Add((service, _) => service.RegisterProvider(provider));
            return this;
        }

        public ResourceManagerBuilder AddProvider<T>(Func<string, IResourceProvider<T>> providerFactory) where T : class, IResource
        {
            providerConfigurators.Add((service, opts) =>
            {
                string path = opts.GetPath<T>();
                service.RegisterProvider(providerFactory(path));
            });
            return this;
        }

        public ResourceManager Build()
        {
            var resourceService = new ResourceService();

            foreach (var configurator in providerConfigurators)
            {
                configurator(resourceService, options);
            }

            return new ResourceManager(resourceService, options);
        }
    }
}