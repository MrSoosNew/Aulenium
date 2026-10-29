using Core.Resource.Loaders;
using Core.Resource.Materials;
using Core.Resource.Utilities;

namespace Engine.Resource.Providers
{
    public class MaterialProvider(IJsonLoader jsonLoader, string basePath, string extension = "mat") : BaseResourceProvider<Material>(basePath)
    {
        protected override IEnumerable<string> ScanFiles()
        {
            if (!Directory.Exists(basePath))
                return [];

            return Directory.GetFiles(basePath, PathUtils.AddExtension("*", extension), SearchOption.AllDirectories)
                .Select(f => PathUtils.GetRelativePath(BasePath, f));
        }

        protected override Material LoadFromSource(string key)
        {
            var path = PathUtils.Combine(BasePath, PathUtils.AddExtension(key, extension));
            var data = jsonLoader.LoadText<MaterialData>(path);

            return new Material(key, data, path);
        }
    }
}