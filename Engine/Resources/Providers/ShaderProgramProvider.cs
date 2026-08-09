using Core.Resources;
using Core.Resources.Data.Shaders;
using Core.Resources.Loaders;
using Engine.Events;

namespace Engine.Resources.Providers
{
    public class ShaderProgramProvider(ITextLoader textLoader, IJsonLoader jsonLoader, string basePath) : IResourceProvider<ShaderProgram>
    {
        private readonly Dictionary<string, ShaderProgram> cache = [];

        public ShaderProgram LoadResource(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            if (cache.TryGetValue(key, out var cached))
            {
                SystemEventService.Instance.Message($"Ресурс '{key}' загружен из кэша", EventCategory.Resources, "ShaderProgramProvider.LoadResource");
                return cached;
            }

            var programJsonPath = Path.Combine(basePath, key);
            var metaData = jsonLoader.LoadText<ShaderMetaData>(programJsonPath);

            var hlslPath = Path.Combine(basePath, metaData.ShaderKey);
            var sourceCode = textLoader.LoadText(hlslPath);

            var data = new ShaderData(sourceCode);

            var program = new ShaderProgram(key, data, metaData);

            cache[key] = program;

            SystemEventService.Instance.Message($"Ресурс '{key}' загружен с диска", EventCategory.Resources, "ShaderProgramProvider.LoadResource");
            return program;
        }

        public bool TryLoadResource(string key, out ShaderProgram resource)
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

        public void AddResource(string key, ShaderProgram data) => cache.TryAdd(key, data);
        public void UnloadResource(string key) => cache.Remove(key);
        public bool HasResource(string key) => cache.ContainsKey(key);
        public void UnloadResources() => cache.Clear();
    }
}