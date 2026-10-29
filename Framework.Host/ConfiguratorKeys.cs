using Core.ECS;
using Core.Host;
using Core.Render;
using Core.Render.Device;
using Core.Resource;
using Core.Resource.Loaders;

namespace Framework.Host
{
    public static class ConfiguratorKeys
    {
        public static readonly ConfiguratorKey<ITextLoader> TextLoader = new("Loaders.Text");
        public static readonly ConfiguratorKey<IJsonLoader> JsonLoader = new("Loaders.Json");
        public static readonly ConfiguratorKey<IModelLoader> ModelLoader = new("Loaders.Model");
        public static readonly ConfiguratorKey<IImageLoader> ImageLoader = new("Loaders.Image");
        public static readonly ConfiguratorKey<ITextLoader> ShaderCacheLoader = new("Loaders.ShaderCache");

        public static readonly ConfiguratorKey<string> ResourceRootPath = new("Resources.RootPath");

        public static readonly ConfiguratorKey<IRenderAdapter> Adapter = new("Render.Adapter");
        public static readonly ConfiguratorKey<nint> WindowHandle = new("Render.WindowHandle");
        public static readonly ConfiguratorKey<int> Width = new("Render.Width");
        public static readonly ConfiguratorKey<int> Height = new("Render.Height");
        public static readonly ConfiguratorKey<bool> VSync = new("Render.VSync");
        public static readonly ConfiguratorKey<string> ShaderCachePath = new("Render.ShaderCachePath");

        public static readonly ConfiguratorKey<IResourceRegistry> ResourceRegistry = new("Services.ResourceRegistry");
        public static readonly ConfiguratorKey<IRender> Render = new("Services.Render");
        public static readonly ConfiguratorKey<IComponentNameMap> ComponentNameMap = new("Services.ComponentRegistry");
        public static readonly ConfiguratorKey<Func<IEntityDatabase>> EntityDatabase = new("Services.EntityDatabase");
    }
}
