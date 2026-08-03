using Core.Resources;
using Core.Resources.Data.Shaders;
using Core.Resources.Loaders;
using Engine.Events;

namespace Engine.Resources.Providers
{
    public class ShaderProvider : IResourceProvider<Shader>
    {
        private readonly ITextLoader textLoader;
        private readonly IJsonLoader jsonLoader;
        private readonly string basePath;
        private readonly Dictionary<string, Shader> cache = new();

        public ShaderProvider(ITextLoader textLoader, IJsonLoader jsonLoader, string basePath)
        {
            this.textLoader = textLoader;
            this.jsonLoader = jsonLoader;
            this.basePath = basePath;
        }

        public Shader LoadResource(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            if (cache.TryGetValue(key, out var cached))
            {
                SystemEventService.Instance.Message($"Ресурс '{key}' загружен из кэша", EventCategory.Resources, "ShaderProvider.LoadResource");
                return cached;
            }

            var hlslPath = Path.Combine(basePath, key);
            var dataPath = hlslPath + ".json";

            var hlslSource = textLoader.LoadText(hlslPath);
            var data = jsonLoader.LoadText<ShaderData>(dataPath);

            var shader = new Shader
            {
                Key = key,
                Data = data,
                Source = hlslSource
            };

            cache[key] = shader;

            SystemEventService.Instance.Message($"Ресурс '{key}' загружен с устройства", EventCategory.Resources, "ShaderProvider.LoadResource");

            return shader;
        }

        public bool TryLoadResource(string key, out Shader resource)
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

        public void AddResource(string key, Shader data)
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