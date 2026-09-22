using Core.ECS.Entities;
using Core.Host;
using Core.Resources;
using Core.Resources.Data.Environments;
using Engine.ECS.Entities;

namespace Framework.Host.Plugins
{
    public class WorldPlugin : IEnginePlugin
    {
        private readonly Dictionary<string, World> worlds = new(StringComparer.OrdinalIgnoreCase);
        private World activeWorld;
        private IEngineConfigurator config;
        private IResourceService resourceService;

        private Func<IEntityDatabase> databaseFactory = () => new EntityDatabase();

        public string Name => "World";

        public World ActiveWorld => activeWorld;
        public IReadOnlyCollection<World> Worlds => worlds.Values;

        public IReadOnlyCollection<string> RequiredServiceKeys =>
        [
            ConfiguratorKeys.ResourceService.Key
        ];

        public IReadOnlyCollection<string> ProvidedServiceKeys => [];

        public WorldPlugin SetDatabaseFactory(Func<IEntityDatabase> factory)
        {
            databaseFactory = factory ?? throw new ArgumentNullException(nameof(factory));
            return this;
        }

        public void Configure(IEngineConfigurator config)
        {
        }

        public void Initialize(IEngineHost engine)
        {
            config = engine.Configurator;
            resourceService = config.Get(ConfiguratorKeys.ResourceService);
        }

        public void Shutdown()
        {
            worlds.Clear();
            activeWorld = null;
            config = null;
            resourceService = null;
        }

        public World CreateWorld(string key, string name = null)
        {
            return CreateWorld(key, name, databaseFactory());
        }

        public World CreateWorld(string key, string name, IEntityDatabase database)
        {
            ArgumentNullException.ThrowIfNull(database);

            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ мира не может быть пустым", nameof(key));

            if (worlds.ContainsKey(key))
                throw new InvalidOperationException($"Мир с ключом '{key}' уже существует");

            name ??= key;
            var world = new World(key, name, database);

            worlds.Add(key, world);
            activeWorld ??= world;

            return world;
        }

        public World LoadWorld(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ мира не может быть пустым", nameof(key));

            var world = resourceService.GetResource<World>(key);

            if (world == null)
                return null;

            if (worlds.TryGetValue(world.Key, out World? value))
                return value;

            worlds[world.Key] = world;
            activeWorld ??= world;

            return world;
        }

        public bool SaveWorld(string key, World world = null)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ мира не может быть пустым", nameof(key));

            world ??= activeWorld;

            if (world == null)
                return false;

            resourceService.SaveResource(key, world);
            return true;
        }

        public bool SetActiveWorld(string key)
        {
            if (!worlds.TryGetValue(key, out var world))
                return false;

            activeWorld = world;
            return true;
        }

        public bool TryGetWorld(string key, out World world)
        {
            return worlds.TryGetValue(key, out world);
        }

        public bool HasWorld(string key)
        {
            return worlds.ContainsKey(key);
        }

        public bool DestroyWorld(string key)
        {
            if (!worlds.TryGetValue(key, out var world))
                return false;

            if (activeWorld == world)
                activeWorld = null;

            worlds.Remove(key);
            return true;
        }

        public void AddSystem(Core.ECS.Systems.ISystem system)
        {
            activeWorld?.AddSystem(system);
        }

        public void Update(float deltaTime)
        {
            activeWorld?.Update(deltaTime);
        }
    }
}