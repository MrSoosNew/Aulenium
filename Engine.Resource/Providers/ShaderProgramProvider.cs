using Core.Resource.Loaders;
using Core.Resource.Shaders;
using Core.Resource.Utilities;

namespace Engine.Resource.Providers
{
    public class ShaderProgramProvider(ITextLoader textLoader, IJsonLoader jsonLoader, string basePath, string extension = "shdr") : BaseResourceProvider<ShaderProgram>(basePath)
    {
        protected override IEnumerable<string> ScanFiles()
        {
            if (!Directory.Exists(basePath))
                return [];

            return Directory.GetFiles(basePath, PathUtils.AddExtension("*", extension), SearchOption.AllDirectories)
                .Select(f => PathUtils.GetRelativePath(basePath, f));
        }

        protected override ShaderProgram LoadFromSource(string key)
        {
            var metaDataPath = PathUtils.Combine(basePath, PathUtils.AddExtension(key, extension));
            var metaData = jsonLoader.LoadText<ShaderMetaData>(metaDataPath);

            var dataPath = PathUtils.Combine(basePath, metaData.ShaderKey);
            var sourceCode = textLoader.LoadText(dataPath);

            var data = new ShaderData(sourceCode);

            return new ShaderProgram(key, data, metaData, metaDataPath);
        }
    }
}