using Core.Resources;
using Core.Resources.Data.Textures;
using Core.Resources.Loaders;

namespace Engine.Resources.Providers
{
    public class TextureProvider(IImageLoader imageLoader, IJsonLoader jsonLoader, string basePath) : IResourceProvider<Texture>
    {
        private readonly Dictionary<string, Texture> cache = [];

        public Texture LoadResource(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            if (cache.TryGetValue(key, out var cached))
                return cached;

            var jsonPath = Path.Combine(basePath, key);
            var metaData = jsonLoader.LoadText<TextureMetaData>(jsonPath);

            var sourcePath = Path.Combine(basePath, metaData.TextureKey);
            var textureData = imageLoader.LoadImage(sourcePath, metaData.Format);

            var texture = new Texture(key, textureData, metaData);

            cache[key] = texture;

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