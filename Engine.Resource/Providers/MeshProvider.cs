using Core.Resource.Geometries;
using Core.Resource.Loaders;
using Core.Resource.Utilities;
using Engine.Resource.Geometries;

namespace Engine.Resource.Providers
{
    public class MeshProvider(IModelLoader modelLoader, IJsonLoader jsonLoader, string basePath, string extension = "mesh") : BaseResourceProvider<Mesh>(basePath)
    {
        protected override IEnumerable<string> ScanFiles()
        {
            if (!Directory.Exists(basePath))
                return [];

            return Directory.GetFiles(basePath, PathUtils.AddExtension("*", extension), SearchOption.AllDirectories)
                .Select(f => PathUtils.GetRelativePath(BasePath, f));
        }

        protected override Mesh LoadFromSource(string key)
        {
            var metaDataPath = PathUtils.Combine(basePath, PathUtils.AddExtension(key, extension));
            var metaData = jsonLoader.LoadText<MeshMetaData>(metaDataPath);

            var dataPath = PathUtils.Combine(basePath, metaData.MeshKey);
            var data = modelLoader.LoadModel(dataPath);

            if (metaData.AutoTangents)
                data = MeshTangentCalculator.CalculateTangents(data);

            return new Mesh(key, data, metaData, metaDataPath);
        }
    }
}