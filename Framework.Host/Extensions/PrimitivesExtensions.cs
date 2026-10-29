using Core.Host;
using Framework.Host.PlaginBuilders;

namespace Framework.Host.Extensions;

public static class PrimitivesExtensions
{
    public static IEngineBuilder UsePrimitivesPlugin(this IEngineBuilder builder, Action<PrimitivesPluginBuilder> configure = null)
    {
        var pluginBuilder = new PrimitivesPluginBuilder();
        configure?.Invoke(pluginBuilder);
        return builder.AddPluginBuilder(pluginBuilder);
    }

    private static IEngineBuilder WithPrimitivesPluginBuilder(this IEngineBuilder builder, Action<PrimitivesPluginBuilder> configure)
    {
        if (!builder.TryGetPluginBuilder(out PrimitivesPluginBuilder pluginBuilder))
            throw new InvalidOperationException("PrimitivesPluginBuilder не добавлен");

        configure(pluginBuilder);
        return builder;
    }
}