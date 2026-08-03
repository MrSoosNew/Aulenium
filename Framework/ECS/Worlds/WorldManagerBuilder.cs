using Core.ECS.Worlds;

namespace Framework.ECS.Worlds
{
    public class WorldManagerBuilder
    {
        private readonly List<Action<IWorldManager>> worldConfigurators = new();
        private string initialWorldName;

        public WorldManagerBuilder CreateWorld(string name, Action<IWorld> configureWorld = null)
        {
            worldConfigurators.Add(manager =>
            {
                var world = manager.CreateWorld(name);
                if (world != null)
                {
                    configureWorld?.Invoke(world);
                }
            });

            return this;
        }

        public WorldManagerBuilder SetActiveWorld(string name)
        {
            initialWorldName = name;

            return this;
        }

        public IWorldManager Build()
        {
            var manager = new WorldManager();

            foreach (var configurator in worldConfigurators)
            {
                configurator(manager);
            }

            if (!string.IsNullOrEmpty(initialWorldName))
            {
                manager.SetActiveWorld(initialWorldName);
            }

            return manager;
        }
    }
}