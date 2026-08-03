using Core.Resources;
using Core.Resources.Data.Textures;
using Core.Resources.Loaders;
using Engine.Events;

namespace Engine.Resources.Providers
{
    public class TextureProvider : IResourceProvider<Texture>
    {
        private readonly IImageLoader imageLoader;
        private readonly string basePath;
        private readonly Dictionary<string, Texture> cache = new();

        public TextureProvider(IImageLoader imageLoader, string basePath)
        {
            this.imageLoader = imageLoader;
            this.basePath = basePath;
        }

        public Texture LoadResource(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            if (cache.TryGetValue(key, out var cached))
            {
                SystemEventService.Instance.Message($"Ресурс '{key}' загружен из кэша", EventCategory.Resources, "TextureProvider.LoadResource");
                return cached;
            }

            var path = Path.Combine(basePath, key);
            var imageData = imageLoader.LoadImage(path);

            var texture = new Texture
            {
                Key = key,
                Data = imageData
            };

            cache[key] = texture;

            SystemEventService.Instance.Message($"Ресурс '{key}' загружен с устройства", EventCategory.Resources, "TextureProvider.LoadResource");

            return texture;
        }

        public bool TryLoadResource(string key, out Texture resource)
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

        public void AddResource(string key, Texture data)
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