using Core.ECS.Components;
using Core.ECS.Entities;
using Core.ECS.Systems;

namespace Core.ECS.Worlds
{
    public interface IWorld : IDisposable
    {
        public string Name { get; }
        public IEntityDatabase Database { get; }
        public IReadOnlyList<ISystem> Systems { get; }

        public void SetName(string name);
        public void AddSystem(ISystem system);
        public EntityId CreateEntity();
        public IEntityBuilder CreateEntityWithBuilder();
        public void DestroyEntity(EntityId id);
        public void Update(float deltaTime);
    }
}