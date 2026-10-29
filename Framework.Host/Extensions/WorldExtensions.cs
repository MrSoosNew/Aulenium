using Core.Host;
using Framework.Host.PluginBuilders;

namespace Framework.Host.Extensions;

public static class WorldExtensions
{
    public static IEngineBuilder UseWorldPlugin(this IEngineBuilder builder, Action<WorldPluginBuilder> configure = null)
    {
        var pluginBuilder = new WorldPluginBuilder();
        configure?.Invoke(pluginBuilder);
        return builder.AddPluginBuilder(pluginBuilder);
    }

    private static IEngineBuilder WithWorldPluginBuilder(this IEngineBuilder builder, Action<WorldPluginBuilder> configure)
    {
        if (!builder.TryGetPluginBuilder(out WorldPluginBuilder pluginBuilder))
            throw new InvalidOperationException("WorldPluginBuilder не добавлен");

        configure(pluginBuilder);
        return builder;
    }
}