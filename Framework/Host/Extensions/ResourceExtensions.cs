using Core.Host;
using Core.Resources;
using Core.Resources.Data.Environments;
using Core.Resources.Data.Geometries;
using Core.Resources.Data.Materials;
using Core.Resources.Data.Shaders;
using Core.Resources.Data.Textures;
using Engine.Resources.Providers;
using Framework.Host.Plugins;

namespace Framework.Host.Extensions
{
    public static class ResourceExtensions
    {
        public static IEngineBuilder UseResourcePlugin(this IEngineBuilder builder, Action<ResourcePlugin> configure = null)
        {
            var plugin = new ResourcePlugin();
            configure?.Invoke(plugin);
            return builder.AddPlugin(plugin);
        }

        public static IEngineBuilder WithDefaultPaths(this IEngineBuilder builder)
        {
            return builder.WithResourcePlugin(plugin =>
            {
                WithRootPath(builder, "Resources/Data");
                WithPathFor<Mesh>(builder, "Meshes/");
                WithPathFor<Texture>(builder, "Textures/");
                WithPathFor<Material>(builder, "Materials/");
                WithPathFor<ShaderProgram>(builder, "Shaders/");
                WithPathFor<World>(builder, "Worlds/");
            });
        }

        public static IEngineBuilder WithRootPath(this IEngineBuilder builder, string path)
        {
            return builder.WithResourcePlugin(plugin =>
            {
                plugin.SetRootPath(path);
            });
        }

        public static IEngineBuilder WithPathFor<T>(this IEngineBuilder builder, string path) where T : class, IResource
        {
            return builder.WithResourcePlugin(plugin =>
            {
                plugin.SetPathFor<T>(path);
            });
        }

        public static IEngineBuilder WithDefaultProviders(this IEngineBuilder builder)
        {
            return builder
                .WithMeshProvider()
                .WithTextureProvider()
                .WithMaterialProvider()
                .WithShaderProgramProvider()
                .WithWorldProvider();
        }

        // Добавление провайдеров: по одному
        public static IEngineBuilder WithMeshProvider(this IEngineBuilder builder)
        {
            return builder.WithProvider((path, cfg) => new MeshProvider(
                cfg.Get(ConfiguratorKeys.ModelLoader),
                cfg.Get(ConfiguratorKeys.JsonLoader),
                path));
        }

        public static IEngineBuilder WithTextureProvider(this IEngineBuilder builder)
        {
            return builder.WithProvider((path, cfg) => new TextureProvider(
                cfg.Get(ConfiguratorKeys.ImageLoader),
                cfg.Get(ConfiguratorKeys.JsonLoader),
                path));
        }

        public static IEngineBuilder WithMaterialProvider(this IEngineBuilder builder)
        {
            return builder.WithProvider((path, cfg) => new MaterialProvider(
                cfg.Get(ConfiguratorKeys.JsonLoader),
                path));
        }

        public static IEngineBuilder WithShaderProgramProvider(this IEngineBuilder builder)
        {
            return builder.WithProvider((path, cfg) => new ShaderProgramProvider(
                cfg.Get(ConfiguratorKeys.TextLoader),
                cfg.Get(ConfiguratorKeys.JsonLoader),
                path));
        }

        public static IEngineBuilder WithWorldProvider(this IEngineBuilder builder)
        {
            return builder.WithProvider((path, cfg) => new WorldProvider(
                cfg.Get(ConfiguratorKeys.JsonLoader),
                path));
        }

        public static IEngineBuilder WithProvider<T>(
            this IEngineBuilder builder,
            Func<string, IEngineConfigurator, IResourceProvider<T>> factory) where T : class, IResource
        {
            return builder.WithResourcePlugin(plugin => plugin.AddProvider(factory));
        }

        private static IEngineBuilder WithResourcePlugin(this IEngineBuilder builder, Action<ResourcePlugin> configure)
        {
            if (!builder.TryGetPlugin(out ResourcePlugin plugin))
                throw new InvalidOperationException("ResourcePlugin не добавлен");

            configure(plugin);
            return builder;
        }
    }
}