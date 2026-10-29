using Core.ECS;
using Core.Host;
using Core.Resource.Loaders;
using Engine.ECS.Pools;
using Engine.ECS.Serializations;
using Framework.Host.PluginBuilders;
using Platform.Resource.ImageSharp.Loaders;
using Platform.Resource.NewtonsoftJson.Loaders;
using Platform.Resource.System.Loaders;

namespace Framework.Host.Extensions;

public static class CoreExtensions
{
    public static IEngineBuilder UseCorePlugin(this IEngineBuilder builder, Action<CorePluginBuilder> configure = null)
    {
        var pluginBuilder = new CorePluginBuilder();
        configure?.Invoke(pluginBuilder);
        return builder.AddPluginBuilder(pluginBuilder);
    }

    public static IEngineBuilder WithDefaultEntityDatabase(this IEngineBuilder builder)
    {
        return builder.WithCorePluginBuilder(b => b.WithConfig(cfg =>
            cfg.Set(ConfiguratorKeys.EntityDatabase, () => new PoolEntityDatabase())));
    }

    public static IEngineBuilder WithEntityDatabase<T>(this IEngineBuilder builder) where T : IEntityDatabase, new()
    {
        return builder.WithCorePluginBuilder(b => b.WithConfig(cfg =>
            cfg.Set(ConfiguratorKeys.EntityDatabase, () => new T())));
    }

    public static IEngineBuilder WithEntityDatabase(this IEngineBuilder builder, Func<IEntityDatabase> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return builder.WithCorePluginBuilder(b => b.WithConfig(cfg =>
            cfg.Set(ConfiguratorKeys.EntityDatabase, factory)));
    }

    public static IEngineBuilder WithDefaultLoaders(this IEngineBuilder builder)
    {
        return builder
            .WithTextLoader(new SystemTextLoader())
            .WithJsonLoader(new NewtonsoftJsonLoader())
            .WithModelLoader(new ObjModelLoader())
            .WithImageLoader(new ImageSharpLoader());
    }

    public static IEngineBuilder WithTextLoader(this IEngineBuilder builder, ITextLoader loader)
    {
        ArgumentNullException.ThrowIfNull(loader);
        return builder.WithCorePluginBuilder(b => b.WithConfig(cfg =>
            cfg.Set(ConfiguratorKeys.TextLoader, loader)));
    }

    public static IEngineBuilder WithJsonLoader(this IEngineBuilder builder, IJsonLoader loader)
    {
        ArgumentNullException.ThrowIfNull(loader);
        return builder.WithCorePluginBuilder(b => b.WithConfig(cfg =>
            cfg.Set(ConfiguratorKeys.JsonLoader, loader)));
    }

    public static IEngineBuilder WithModelLoader(this IEngineBuilder builder, IModelLoader loader)
    {
        ArgumentNullException.ThrowIfNull(loader);
        return builder.WithCorePluginBuilder(b => b.WithConfig(cfg =>
            cfg.Set(ConfiguratorKeys.ModelLoader, loader)));
    }

    public static IEngineBuilder WithImageLoader(this IEngineBuilder builder, IImageLoader loader)
    {
        ArgumentNullException.ThrowIfNull(loader);
        return builder.WithCorePluginBuilder(b => b.WithConfig(cfg =>
            cfg.Set(ConfiguratorKeys.ImageLoader, loader)));
    }

    public static IEngineBuilder WithDefaultComponentRegistry(this IEngineBuilder builder)
    {
        return builder.WithComponentRegistry(new ComponentNameMap());
    }

    public static IEngineBuilder WithComponentRegistry(this IEngineBuilder builder, IComponentNameMap registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        return builder.WithCorePluginBuilder(b => b.WithConfig(cfg =>
            cfg.Set(ConfiguratorKeys.ComponentNameMap, registry)));
    }

    private static IEngineBuilder WithCorePluginBuilder(this IEngineBuilder builder, Action<CorePluginBuilder> configure)
    {
        if (!builder.TryGetPluginBuilder(out CorePluginBuilder pluginBuilder))
            throw new InvalidOperationException("CorePluginBuilder не добавлен");

        configure(pluginBuilder);
        return builder;
    }
}