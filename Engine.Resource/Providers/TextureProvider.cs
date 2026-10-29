using Core.Resource.Loaders;
using Core.Resource.Textures;
using Core.Resource.Utilities;

namespace Engine.Resource.Providers
{
    public class TextureProvider(IImageLoader imageLoader, IJsonLoader jsonLoader, string basePath, string extension = "tex") : BaseResourceProvider<Texture>(basePath)
    {
        protected override IEnumerable<string> ScanFiles()
        {
            if (!Directory.Exists(basePath))
                return [];

            return Directory.GetFiles(basePath, PathUtils.AddExtension("*", extension), SearchOption.AllDirectories)
                .Select(f => PathUtils.GetRelativePath(basePath, f));
        }

        protected override Texture LoadFromSource(string key)
        {
            var metaDataPath = PathUtils.Combine(basePath, PathUtils.AddExtension(key, extension));
            var metaData = jsonLoader.LoadText<TextureMetaData>(metaDataPath);

            var dataPath = PathUtils.Combine(basePath, metaData.TextureKey);
            var data = imageLoader.LoadImage(dataPath, metaData.Format);

            return new Texture(key, data, metaData, metaDataPath);
        }
    }
}