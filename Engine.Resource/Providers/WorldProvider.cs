using Core.ECS;
using Core.Resource.Environments;
using Core.Resource.Loaders;
using Core.Resource.Utilities;
using Engine.ECS.Serializations;

namespace Engine.Resource.Providers
{
    public class WorldProvider(
        IJsonLoader jsonLoader, 
        IComponentNameMap componentRegistry,
        Func<IEntityDatabase> databaseFactory, 
        string basePath, 
        string extension = "wld") : BaseSaveableRemovableResourceProvider<World>(basePath)
    {
        protected override IEnumerable<string> ScanFiles()
        {
            if (!Directory.Exists(basePath))
                return [];

            return Directory.GetFiles(basePath, PathUtils.AddExtension("*", extension), SearchOption.AllDirectories)
                .Select(f => PathUtils.GetRelativePath(basePath, f));
        }

        protected override World LoadFromSource(string key)
        {
            var dataPath = PathUtils.Combine(basePath, PathUtils.AddExtension(key, extension));
            var data = jsonLoader.LoadText<WorldData>(dataPath);

            var database = databaseFactory();
            var world = new World(key, data.Name, database, dataPath);
            var serializer = new WorldSerializer(jsonLoader, componentRegistry);
            serializer.Deserialize(world, data);

            return world;
        }

        protected override void SaveToSource(string key, World resource)
        {
            var path = PathUtils.Combine(basePath, PathUtils.AddExtension(key, extension));

            resource.SetFullPath(path);

            var serializer = new WorldSerializer(jsonLoader, componentRegistry);
            var worldData = serializer.Serialize(resource);

            jsonLoader.SaveText(path, worldData);
        }

        protected override void DeleteFromSource(string key)
        {
            var path = PathUtils.Combine(BasePath, PathUtils.AddExtension(key, extension));

            if (File.Exists(path))
                File.Delete(path);
        }
    }
}