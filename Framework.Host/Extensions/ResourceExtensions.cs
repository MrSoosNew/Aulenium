using Core.Host;
using Core.Resource;
using Core.Resource.Environments;
using Core.Resource.Geometries;
using Core.Resource.Materials;
using Core.Resource.Shaders;
using Core.Resource.Textures;
using Engine.Resource.Providers;
using Framework.Host.PlaginBuilders;

namespace Framework.Host.Extensions;

public static class ResourceExtensions
{
    public static IEngineBuilder UseResourcePlugin(this IEngineBuilder builder, Action<ResourcePluginBuilder> configure = null)
    {
        var pluginBuilder = new ResourcePluginBuilder();
        configure?.Invoke(pluginBuilder);
        return builder.AddPluginBuilder(pluginBuilder);
    }

    public static IEngineBuilder WithDefaultPaths(this IEngineBuilder builder)
    {
        return builder.WithResourcePluginBuilder(b =>
        {
            b.WithRootPath("Resources/Data");
            b.WithPathFor<Mesh>("Meshes/");
            b.WithPathFor<Texture>("Textures/");
            b.WithPathFor<Material>("Materials/");
            b.WithPathFor<ShaderProgram>("Shaders/");
            b.WithPathFor<World>("Worlds/");
        });
    }

    public static IEngineBuilder WithRootPath(this IEngineBuilder builder, string path)
    {
        return builder.WithResourcePluginBuilder(b => b.WithRootPath(path));
    }

    public static IEngineBuilder WithPathFor<T>(this IEngineBuilder builder, string path) where T : class, IResource
    {
        return builder.WithResourcePluginBuilder(b => b.WithPathFor<T>(path));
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

    public static IEngineBuilder WithMeshProvider(this IEngineBuilder builder)
    {
        return builder.WithResourcePluginBuilder(b => b.WithProvider((path, cfg) => new MeshProvider(
            cfg.Get(ConfiguratorKeys.ModelLoader),
            cfg.Get(ConfiguratorKeys.JsonLoader),
            path)));
    }

    public static IEngineBuilder WithTextureProvider(this IEngineBuilder builder)
    {
        return builder.WithResourcePluginBuilder(b => b.WithProvider((path, cfg) => new TextureProvider(
            cfg.Get(ConfiguratorKeys.ImageLoader),
            cfg.Get(ConfiguratorKeys.JsonLoader),
            path)));
    }

    public static IEngineBuilder WithMaterialProvider(this IEngineBuilder builder)
    {
        return builder.WithResourcePluginBuilder(b => b.WithProvider((path, cfg) => new MaterialProvider(
            cfg.Get(ConfiguratorKeys.JsonLoader),
            path)));
    }

    public static IEngineBuilder WithShaderProgramProvider(this IEngineBuilder builder)
    {
        return builder.WithResourcePluginBuilder(b => b.WithProvider((path, cfg) => new ShaderProgramProvider(
            cfg.Get(ConfiguratorKeys.TextLoader),
            cfg.Get(ConfiguratorKeys.JsonLoader),
            path)));
    }

    public static IEngineBuilder WithWorldProvider(this IEngineBuilder builder)
    {
        return builder.WithResourcePluginBuilder(b => b.WithProvider((path, cfg) => new WorldProvider(
            cfg.Get(ConfiguratorKeys.JsonLoader),
            cfg.Get(ConfiguratorKeys.ComponentNameMap),
            cfg.Get(ConfiguratorKeys.EntityDatabase),
            path)));
    }

    public static IEngineBuilder WithProvider<T>(
        this IEngineBuilder builder,
        Func<string, IEngineConfigurator, IResourceProvider<T>> factory) where T : class, IResource
    {
        return builder.WithResourcePluginBuilder(b => b.WithProvider(factory));
    }

    private static IEngineBuilder WithResourcePluginBuilder(
        this IEngineBuilder builder, 
        Action<ResourcePluginBuilder> configure)
    {
        if (!builder.TryGetPluginBuilder(out ResourcePluginBuilder pluginBuilder))
            throw new InvalidOperationException("ResourcePluginBuilder не добавлен");

        configure(pluginBuilder);
        return builder;
    }
}