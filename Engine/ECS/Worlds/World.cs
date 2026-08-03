using Core.ECS.Components;
using Core.ECS.Entities;
using Core.ECS.Systems;
using Core.ECS.Worlds;
using Engine.ECS.Entities;
using Engine.Events;

namespace Engine.ECS.Worlds
{
    public class World : IWorld
    {
        private string name;
        private readonly IEntityDatabase database;
        private readonly List<ISystem> systems = new();

        public World(string name, IEntityDatabase database)
        {
            this.name = name;
            this.database = database;
            SystemEventService.Instance.Message($"World '{name}' создан", EventCategory.ECS, "World.ctor");
        }

        public IEntityDatabase Database => database;
        public IReadOnlyList<ISystem> Systems => systems;
        public string Name => name;

        public void SetName(string name)
        {
            this.name = name;
        }

        public void AddSystem(ISystem system)
        {
            ArgumentNullException.ThrowIfNull(system);
            systems.Add(system);
            SortSystemsByPriority();
            SystemEventService.Instance.Message($"Добавлена система: {system.GetType().Name} в мир '{name}'", EventCategory.ECS, "World.AddSystem");
        }

        public EntityId CreateEntity()
        {
            var id = database.CreateEntity();
            SystemEventService.Instance.Message($"Создана сущность (id: {id}) в мире '{name}'", EventCategory.ECS, "World.CreateEntity");

            return id;
        }

        public IEntityBuilder CreateEntityWithBuilder()
        {
            var id = CreateEntity();

            return new EntityBuilder(id, database);
        }

        public void DestroyEntity(EntityId id)
        {
            database.DestroyEntity(id);
            SystemEventService.Instance.Message($"Удалена сущность (id: {id}) из мира '{name}'", EventCategory.ECS, "World.DestroyEntity");
        }

        public void Update(float deltaTime)
        {
            foreach (var system in systems)
            {
                system.Update(database, deltaTime);
            }
        }

        public void Dispose()
        {
            systems.Clear();
            database.Dispose();
            SystemEventService.Instance.Message($"World '{name}' уничтожен", EventCategory.ECS, "World.Dispose");
        }

        private void SortSystemsByPriority()
        {
            systems.Sort((a, b) => a.Priority.CompareTo(b.Priority));
        }
    }
}