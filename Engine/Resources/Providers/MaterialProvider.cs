using Core.Resources;
using Core.Resources.Data.Materials;
using Core.Resources.Loaders;
using Engine.Events;

namespace Engine.Resources.Providers
{
    public class MaterialProvider : IResourceProvider<Material>
    {
        private readonly IJsonLoader jsonLoader;
        private readonly string basePath;
        private readonly Dictionary<string, Material> cache = new();

        public MaterialProvider(IJsonLoader jsonLoader, string basePath)
        {
            this.jsonLoader = jsonLoader;
            this.basePath = basePath;
        }

        public Material LoadResource(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            if (cache.TryGetValue(key, out var cached))
            {
                SystemEventService.Instance.Message($"Ресурс '{key}' загружен из кэша", EventCategory.Resources, "MaterialProvider.LoadResource");
                return cached;
            }

            var path = Path.Combine(basePath, key);
            var data = jsonLoader.LoadText<MaterialData>(path);

            var material = new Material
            {
                Key = key,
                Data = data
            };

            cache[key] = material;

            SystemEventService.Instance.Message($"Ресурс '{key}' загружен с устройства", EventCategory.Resources, "MaterialProvider.LoadResource");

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

        public void AddResource(string key, Material data)
        {
            if (HasResource(key))
                return;

            cache.Add(key, data);
        }

        public void UnloadResource(string key)
        {
            cache.Remove(key);
        }

        public bool HasResource(string key)
        {
            return cache.ContainsKey(key);
        }

        public void UnloadResources()
        {
            cache.Clear();
        }
    }
}