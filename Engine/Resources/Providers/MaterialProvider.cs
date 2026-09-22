using Core.Resources;
using Core.Resources.Data.Materials;
using Core.Resources.Loaders;

namespace Engine.Resources.Providers
{
    public class MaterialProvider(IJsonLoader jsonLoader, string basePath) : IResourceProvider<Material>
    {
        private readonly Dictionary<string, Material> cache = [];

        public Material LoadResource(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            if (cache.TryGetValue(key, out var cached))
                return cached;

            var path = Path.Combine(basePath, key);
            var data = jsonLoader.LoadText<MaterialData>(path);

            var material = new Material(key, data);

            cache[key] = material;

            return material;
        }

        public bool TryLoadResource(string key, out Material resource)
        {
            resource = null;

            if (string.IsNullOrEmpty(key))
                return false;

            bool isCached = cache.TryGetValue(key, out resource);

            if (isCached) return true;
            else
            {
                try
                {
                    resource = LoadResource(key);
                }
                catch (Exception)
                {
                    resource = null;

                    return false;
                }
            }

            return true;
        }

        public void AddResource(string key, Material data) => cache.TryAdd(key, data);
        public void UnloadResource(string key) => cache.Remove(key);
        public bool HasResource(string key) => cache.ContainsKey(key);
        public void UnloadResources() => cache.Clear();
    }
}