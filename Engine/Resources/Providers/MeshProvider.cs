using Core.Resources;
using Core.Resources.Data.Geometries;
using Core.Resources.Loaders;
using Engine.Events;

namespace Engine.Resources.Providers
{
    public class MeshProvider : IResourceProvider<Mesh>
    {
        private readonly IModelLoader modelLoader;
        private readonly string basePath;
        private readonly Dictionary<string, Mesh> cache = new();

        public MeshProvider(IModelLoader modelLoader, string basePath)
        {
            this.modelLoader = modelLoader;
            this.basePath = basePath;
        }

        public Mesh LoadResource(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            if (cache.TryGetValue(key, out var cached))
            {
                SystemEventService.Instance.Message($"Ресурс '{key}' загружен из кэша", EventCategory.Resources, "MeshProvider.LoadResource");
                return cached;
            }
                
            var path = Path.Combine(basePath, key);
            var meshData = modelLoader.LoadModel(path);

            var mesh = new Mesh
            {
                Key = key,
                Data = meshData
            };

            cache[key] = mesh;

            SystemEventService.Instance.Message($"Ресурс '{key}' загружен с устройства", EventCategory.Resources, "MeshProvider.LoadResource");

            return mesh;
        }

        public bool TryLoadResource(string key, out Mesh resource)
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

        public void AddResource(string key, Mesh data)
        {
            if (HasResource(key))
                throw new InvalidOperationException($"Ресурс '{key}' уже зарегистрирован");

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