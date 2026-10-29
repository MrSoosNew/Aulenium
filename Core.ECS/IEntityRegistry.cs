using Core.ECS.Queries;

namespace Core.ECS
{
    public interface IEntityRegistry
    {
        EntityId CreateEntity();
        void DestroyEntity(EntityId entityId);
        bool IsEntityExists(EntityId entityId);
        IEnumerable<EntityId> GetAllEntities();
    }

    public interface IComponentMetadata
    {
        IEnumerable<Type> GetComponentTypes(EntityId entityId);
    }

    public interface ITypedComponentStore
    {
        void AddComponent<T>(EntityId entityId, T component) where T : struct, IComponent;
        void RemoveComponent<T>(EntityId entityId) where T : struct, IComponent;
        bool HasComponent<T>(EntityId entityId) where T : struct, IComponent;
        ref T GetComponent<T>(EntityId entityId) where T : struct, IComponent;
    }

    public interface IUntypedComponentStore
    {
        bool HasComponent(EntityId entityId, Type componentType);
        object GetComponent(EntityId entityId, Type componentType);
        void SetComponent(EntityId entityId, Type componentType, object value);
        void AddComponent(EntityId entityId, Type componentType, object value);
        void RemoveComponent(EntityId entityId, Type componentType);
    }

    public interface IComponentQueryProvider
    {
        Query1Enumerable<T> Query<T>() 
            where T : struct, IComponent;
        Query2Enumerable<T1, T2> Query<T1, T2>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent;
        Query3Enumerable<T1, T2, T3> Query<T1, T2, T3>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent;
        Query4Enumerable<T1, T2, T3, T4> Query<T1, T2, T3, T4>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent;
        Query5Enumerable<T1, T2, T3, T4, T5> Query<T1, T2, T3, T4, T5>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent
            where T5 : struct, IComponent;
        Query6Enumerable<T1, T2, T3, T4, T5, T6> Query<T1, T2, T3, T4, T5, T6>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent
            where T5 : struct, IComponent
            where T6 : struct, IComponent;
    }

    public interface IComponentStore : IComponentMetadata, ITypedComponentStore, IUntypedComponentStore
    {

    }

    public interface IEntityDatabase : IEntityRegistry, IComponentStore, IComponentQueryProvider, IDisposable
    {
        IEntityBuilder CreateEntityWithBuilder();
    }
}