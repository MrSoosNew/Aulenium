using Core.ECS;

namespace Core.Resource.Environments
{
    public class World(string key, string name, IEntityDatabase database, string fullPath = "") : IResource
    {
        private readonly List<ISystem> systems = [];

        public string Key => key;
        public string Name => name;
        public string FullPath => fullPath;
        public IEntityDatabase Database => database;
        public IReadOnlyList<ISystem> Systems => systems;

        public void SetFullPath(string newPath)
        {
            fullPath = newPath;
        }

        public void SetName(string newName)
        {
            name = newName;
        }

        public void AddSystem(ISystem system)
        {
            ArgumentNullException.ThrowIfNull(system);

            systems.Add(system);
            SortSystemsByPriority();
        }

        public EntityId CreateEntity()
        {
            return database.CreateEntity();
        }

        public IEntityBuilder CreateEntityWithBuilder()
        {
            return database.CreateEntityWithBuilder();
        }

        public void Update(float deltaTime)
        {
            foreach (var system in systems)
                system.Update(database, deltaTime);
        }

        private void SortSystemsByPriority()
        {
            systems.Sort((a, b) => a.Priority.CompareTo(b.Priority));
        }
    }
}