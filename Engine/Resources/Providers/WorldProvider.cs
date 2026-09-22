using Core.Resources;
using Core.Resources.Data.Environments;
using Core.Resources.Loaders;
using Engine.ECS.Entities;
using Engine.ECS.Serializations;

namespace Engine.Resources.Providers
{
    public class WorldProvider(IJsonLoader jsonLoader, string basePath) : ISaveableResourceProvider<World>
    {
        private readonly Dictionary<string, World> cache = [];
        private readonly WorldSerializer serializer = new(jsonLoader);

        public World LoadResource(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            if (cache.TryGetValue(key, out var cached))
                return cached;

            var path = Path.Combine(basePath, key);
            var worldData = jsonLoader.LoadText<WorldData>(path);

            var world = new World(key, worldData.Name, new EntityDatabase());
            serializer.Deserialize(world, worldData);

            cache[key] = world;

            return world;
        }

        public bool TryLoadResource(string key, out World resource)
        {
            resource = null;
            if (string.IsNullOrEmpty(key))
                return false;

            if (cache.TryGetValue(key, out resource))
                return true;

            try
            {
                resource = LoadResource(key);
                return resource != null;
            }
            catch
            {
                return false;
            }
        }

        public void SaveResource(string key, World resource)
        {
            var path = Path.Combine(basePath, key);
            var worldData = serializer.Serialize(resource);

            jsonLoader.SaveText(path, worldData);
            cache[key] = resource;
        }

        public bool TrySaveResource(string key, World resource)
        {
            try
            {
                SaveResource(key, resource);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void AddResource(string key, World data) => cache.TryAdd(key, data);
        public void UnloadResource(string key) => cache.Remove(key);
        public bool HasResource(string key) => cache.ContainsKey(key);
        public void UnloadResources() => cache.Clear();
    }
}