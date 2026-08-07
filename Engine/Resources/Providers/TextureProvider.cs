using Core.Resources;
using Core.Resources.Data.Textures;
using Core.Resources.Loaders;
using Engine.Events;

namespace Engine.Resources.Providers
{
    public class TextureProvider : IResourceProvider<Texture>
    {
        private readonly IJsonLoader jsonLoader;
        private readonly IImageLoader imageLoader;
        private readonly string basePath;
        private readonly Dictionary<string, Texture> cache = new();

        public TextureProvider(
            IJsonLoader jsonLoader,
            IImageLoader imageLoader,
            string basePath)
        {
            this.jsonLoader = jsonLoader;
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

            var jsonPath = Path.Combine(basePath, key);
            var metaData = jsonLoader.LoadText<TextureMetaData>(jsonPath);

            var sourcePath = Path.Combine(basePath, metaData.Source);
            var textureData = imageLoader.LoadImage(sourcePath, metaData.Format);

            var texture = new Texture
            {
                Key = key,
                MetaData = metaData,
                Data = textureData
            };

            cache[key] = texture;

            SystemEventService.Instance.Message($"Ресурс '{key}' загружен с диска", EventCategory.Resources, "TextureProvider.LoadResource");
            return texture;
        }

        public bool TryLoadResource(string key, out Texture resource)
        {
            resource = null;
            if (string.IsNullOrEmpty(key)) return false;
            if (cache.TryGetValue(key, out resource)) return true;

            try
            {
                resource = LoadResource(key);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void AddResource(string key, Texture data) => cache.TryAdd(key, data);
        public void UnloadResource(string key) => cache.Remove(key);
        public bool HasResource(string key) => cache.ContainsKey(key);
        public void UnloadResources() => cache.Clear();
    }
}