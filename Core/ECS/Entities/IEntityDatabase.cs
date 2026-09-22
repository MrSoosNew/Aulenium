using Core.ECS.Components;
using Core.ECS.Queries;

namespace Core.ECS.Entities
{
    public interface IEntityDatabase : IDisposable
    {
        public EntityId CreateEntity();
        public IEntityBuilder CreateEntityWithBuilder();
        public void DestroyEntity(EntityId id);
        public bool IsEntityExists(EntityId id);

        public IEnumerable<EntityId> GetAllEntities();

        public void AddComponent<T>(EntityId id, T component) where T : struct, IComponent;
        public void RemoveComponent<T>(EntityId id) where T : struct, IComponent;
        public bool HasComponent<T>(EntityId id) where T : struct, IComponent;
        public ref T GetComponent<T>(EntityId id) where T : struct, IComponent;

        public Query1Enumerable<T> Query<T>()
            where T : struct, IComponent;
        public Query2Enumerable<T1, T2> Query<T1, T2>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent;
        public Query3Enumerable<T1, T2, T3> Query<T1, T2, T3>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent;
        public Query4Enumerable<T1, T2, T3, T4> Query<T1, T2, T3, T4>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent;
        public Query5Enumerable<T1, T2, T3, T4, T5> Query<T1, T2, T3, T4, T5>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent
            where T5 : struct, IComponent;

        public Query6Enumerable<T1, T2, T3, T4, T5, T6> Query<T1, T2, T3, T4, T5, T6>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent
            where T5 : struct, IComponent
            where T6 : struct, IComponent;
    }
}