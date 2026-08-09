using Core.Resources;
using Core.Resources.Data.Geometries;
using Core.Resources.Loaders;
using Engine.Events;
using Engine.Resources.Data.Meshes;

namespace Engine.Resources.Providers
{
    public class MeshProvider(IModelLoader modelLoader, IJsonLoader jsonLoader, string basePath) : IResourceProvider<Mesh>
    {
        private readonly Dictionary<string, Mesh> cache = [];

        public Mesh LoadResource(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            if (cache.TryGetValue(key, out var cached))
            {
                SystemEventService.Instance.Message($"Ресурс '{key}' загружен из кэша", EventCategory.Resources, "MeshProvider.LoadResource");
                return cached;
            }

            var dataPath = Path.Combine(basePath, key);
            var metaData = jsonLoader.LoadText<MeshMetaData>(dataPath);

            var metaDataPath = Path.Combine(basePath, metaData.MeshKey);
            var data = modelLoader.LoadModel(metaDataPath);

            if (metaData.AutoTangents)
                data = MeshTangentCalculator.CalculateTangents(data);

            var mesh = new Mesh(key, data, metaData);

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

            if (isCached) 
                return true;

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