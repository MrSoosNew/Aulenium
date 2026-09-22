using Core.ECS.Entities;
using Core.Host;
using Engine.ECS.Entities;
using Framework.Host.Plugins;

namespace Framework.Host.Extensions
{
    public static class WorldExtensions
    {
        public static IEngineBuilder UseWorldPlugin(this IEngineBuilder builder)
        {
            return builder.AddPlugin(new WorldPlugin());
        }

        public static IEngineBuilder WithDefaultDatabase(this IEngineBuilder builder)
        {
            return WithDatabaseFactory(builder, () => new EntityDatabase());
        }

        public static IEngineBuilder WithDatabaseFactory(this IEngineBuilder builder, Func<IEntityDatabase> factory)
        {
            return builder.WithWorldPlugin(plugin => plugin.SetDatabaseFactory(factory));
        }

        private static IEngineBuilder WithWorldPlugin(this IEngineBuilder builder, Action<WorldPlugin> configure)
        {
            if (!builder.TryGetPlugin(out WorldPlugin plugin))
                throw new InvalidOperationException("ResourcePlugin не добавлен");

            configure(plugin);
            return builder;
        }
    }
}