using Core.ECS;
using Core.Host;
using Core.Resource;
using Core.Resource.Environments;

namespace Framework.Host.Plugins;

public class WorldPlugin : PluginBase
{
    private Func<IEntityDatabase> databaseFactory;
    private readonly Dictionary<string, World> worlds = new(StringComparer.OrdinalIgnoreCase);

    private World activeWorld;
    private IEngineConfigurator config;
    private IResourceRegistry resourceService;

    internal WorldPlugin(List<Action<IEngineConfigurator>> configActions) : base(configActions)
    {

    }

    public override string Name => "World";

    public World ActiveWorld => activeWorld;
    public IReadOnlyCollection<World> Worlds => worlds.Values;
    public int WorldCount => worlds.Count;

    public override IReadOnlyCollection<string> RequiredServiceKeys =>
    [
        ConfiguratorKeys.ResourceRegistry.Key,
        ConfiguratorKeys.EntityDatabase.Key
    ];

    public override IReadOnlyCollection<string> ProvidedServiceKeys =>
    [

    ];

    public override void Initialize(IEngineHost engine)
    {
        config = engine.Configurator;
        resourceService = config.Get(ConfiguratorKeys.ResourceRegistry);
        databaseFactory = config.Get(ConfiguratorKeys.EntityDatabase);
    }

    public override void Shutdown()
    {
        foreach (var world in worlds.Values)
            world.Database?.Dispose();

        worlds.Clear();
        activeWorld = null;
        config = null;
        resourceService = null;
    }

    public World CreateWorld(string key, string name = null)
    {
        ValidateKey(key);

        if (worlds.ContainsKey(key))
            throw new InvalidOperationException($"Мир с ключом '{key}' уже существует");

        name ??= key;
        var database = databaseFactory();
        var world = new World(key, name, database);

        if (!SaveWorldInternal(key, world))
            throw new InvalidOperationException($"Не удалось сохранить мир '{key}'");

        var loadedWorld = LoadWorld(key) ?? throw new InvalidOperationException($"Не удалось загрузить созданный мир '{key}'");
        activeWorld ??= loadedWorld;

        return loadedWorld;
    }

    public bool TryCreateWorld(string key, string name, out World world)
    {
        world = null;

        if (string.IsNullOrWhiteSpace(key) || worlds.ContainsKey(key))
            return false;

        try
        {
            world = CreateWorld(key, name);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public World LoadWorld(string key)
    {
        ValidateKey(key);

        if (TryGetWorld(key, out var existing))
            return existing;

        var world = resourceService.GetResource<World>(key);
        if (world == null)
            return null;

        worlds[world.Key] = world;
        return world;
    }

    public bool TryLoadWorld(string key, out World world)
    {
        world = LoadWorld(key);
        return world != null;
    }

    public World LoadAndSetActiveWorld(string key)
    {
        var world = LoadWorld(key);
        if (world != null)
            SetActiveWorld(key);
        return world;
    }

    public bool SaveWorld(string key, World world = null)
    {
        world ??= activeWorld;

        if (world != null && !string.Equals(world.Key, key, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"Ключ '{key}' не совпадает с ключом мира '{world.Key}'");

        return SaveWorldInternal(key, world);
    }

    public bool SaveWorldAs(string newKey)
    {
        ValidateKey(newKey);

        if (activeWorld == null)
            return false;

        var oldKey = activeWorld.Key;

        if (!SaveWorldInternal(newKey, activeWorld))
            return false;

        if (!string.Equals(oldKey, newKey, StringComparison.OrdinalIgnoreCase))
        {
            worlds.Remove(oldKey);
            worlds[newKey] = activeWorld;
        }

        return true;
    }

    public bool TrySaveWorld(string key, World world = null)
    {
        try
        {
            return SaveWorld(key, world);
        }
        catch
        {
            return false;
        }
    }

    public bool TrySaveWorldAs(string newKey)
    {
        try
        {
            return SaveWorldAs(newKey);
        }
        catch
        {
            return false;
        }
    }

    private bool SaveWorldInternal(string key, World world)
    {
        ValidateKey(key);

        if (world == null)
            return false;

        try
        {
            resourceService.SaveResource(key, world);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool DeleteWorld(string key)
    {
        ValidateKey(key);

        UnloadWorldFromMemory(key);
        return resourceService.TryDeleteResource<World>(key);
    }

    public bool TryDeleteWorld(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return false;

        try
        {
            return DeleteWorld(key);
        }
        catch
        {
            return false;
        }
    }

    public World? GetWorld(string key)
    {
        return worlds.TryGetValue(key, out var world) ? world : null;
    }

    public bool DestroyWorld(string key)
    {
        ValidateKey(key);
        return UnloadWorldFromMemory(key);
    }

    public bool SetActiveWorld(string key)
    {
        ValidateKey(key);

        if (!TryGetWorld(key, out var world))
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

    public IEnumerable<string> GetWorldKeys() => worlds.Keys;

    public void AddSystem(ISystem system)
    {
        ArgumentNullException.ThrowIfNull(system);
        activeWorld?.AddSystem(system);
    }

    public void AddSystem(string key, ISystem system)
    {
        ArgumentNullException.ThrowIfNull(system);
        ValidateKey(key);

        if (TryGetWorld(key, out var world))
            world.AddSystem(system);
    }

    public void Update(float deltaTime)
    {
        activeWorld?.Update(deltaTime);
    }

    public void Update(string key, float deltaTime)
    {
        ValidateKey(key);

        if (TryGetWorld(key, out var world))
            world.Update(deltaTime);
    }

    private bool UnloadWorldFromMemory(string key)
    {
        if (!TryGetWorld(key, out var world))
            return false;

        world.Database?.Dispose();
        worlds.Remove(key);

        if (activeWorld == world)
            activeWorld = null;

        return true;
    }

    private static void ValidateKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Ключ мира не может быть пустым", nameof(key));
    }
}