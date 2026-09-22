using Core.Host;
using Core.Resource.Loaders;
using Platform.Resource.ImageSharp.Loaders;
using Platform.Resource.System.Loaders;
using Platform.Resource.NewtonsoftJson.Loaders;

namespace Framework.Host.Extensions
{
    public static class LoaderExtensions
    {
        public static IEngineBuilder UseDefaultLoaders(this IEngineBuilder builder)
        {
            return builder.ConfigureConfigurator(cfg =>
            {
                UseTextLoader(builder, new SystemTextLoader());
                UseJsonLoader(builder, new NewtonsoftJsonLoader());
                UseModelLoader(builder, new ObjModelLoader());
                UseImageLoader(builder, new ImageSharpLoader());
            });
        }

        public static IEngineBuilder UseTextLoader(this IEngineBuilder builder, ITextLoader loader)
        {
            return builder.ConfigureConfigurator(cfg =>
            {
                if (!cfg.Has(ConfiguratorKeys.TextLoader))
                    cfg.Set(ConfiguratorKeys.TextLoader, loader);
            });
        }

        public static IEngineBuilder UseJsonLoader(this IEngineBuilder builder, IJsonLoader loader)
        {
            return builder.ConfigureConfigurator(cfg => 
            {
                if (!cfg.Has(ConfiguratorKeys.JsonLoader))
                    cfg.Set(ConfiguratorKeys.JsonLoader, loader);
            });
        }

        public static IEngineBuilder UseModelLoader(this IEngineBuilder builder, IModelLoader loader)
        {
            return builder.ConfigureConfigurator(cfg => 
            {
                if (!cfg.Has(ConfiguratorKeys.ModelLoader))
                    cfg.Set(ConfiguratorKeys.ModelLoader, loader);
            });
        }

        public static IEngineBuilder UseImageLoader(this IEngineBuilder builder, IImageLoader loader)
        {
            return builder.ConfigureConfigurator(cfg => 
            {
                if (!cfg.Has(ConfiguratorKeys.ImageLoader))
                    cfg.Set(ConfiguratorKeys.ImageLoader, loader);
            });
        }
    }
}