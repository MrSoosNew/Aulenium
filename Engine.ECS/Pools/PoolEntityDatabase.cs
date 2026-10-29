using Core.ECS;
using Core.ECS.Queries;
using Engine.ECS.Types;

namespace Engine.ECS.Pools;

public sealed class PoolEntityDatabase : IEntityDatabase
{
    private readonly ComponentPoolStorage storage;
    private readonly PoolEntityRegistry registry;
    private readonly PoolComponentStore components;
    private readonly PoolComponentQueryProvider queries;

    public PoolEntityDatabase()
    {
        storage = new ComponentPoolStorage(new ComponentTypeTable());
        registry = new PoolEntityRegistry(storage);
        components = new PoolComponentStore(registry, storage);
        queries = new PoolComponentQueryProvider(storage);
    }

    public PoolEntityDatabase(IComponentTypeTable typeTable)
    {
        storage = new ComponentPoolStorage(typeTable);
        registry = new PoolEntityRegistry(storage);
        components = new PoolComponentStore(registry, storage);
        queries = new PoolComponentQueryProvider(storage);
    }

    public EntityId CreateEntity()
    {
        return registry.CreateEntity();
    }

    public IEntityBuilder CreateEntityWithBuilder()
    {
        var entityId = CreateEntity();
        return new EntityBuilder(entityId, this);
    }

    public void DestroyEntity(EntityId entityId)
    {
        registry.DestroyEntity(entityId);
    }

    public bool IsEntityExists(EntityId entityId)
    {
        return registry.IsEntityExists(entityId);
    }

    public IEnumerable<EntityId> GetAllEntities()
    {
        return registry.GetAllEntities();
    }

    public IEnumerable<Type> GetComponentTypes(EntityId entityId)
    {
        return components.GetComponentTypes(entityId);
    }

    public void AddComponent<T>(EntityId entityId, T component)
        where T : struct, IComponent
    {
        components.AddComponent(entityId, component);
    }

    public void RemoveComponent<T>(EntityId entityId)
        where T : struct, IComponent
    {
        components.RemoveComponent<T>(entityId);
    }

    public bool HasComponent<T>(EntityId entityId)
        where T : struct, IComponent
    {
        return components.HasComponent<T>(entityId);
    }

    public ref T GetComponent<T>(EntityId entityId)
        where T : struct, IComponent
    {
        return ref components.GetComponent<T>(entityId);
    }

    public bool HasComponent(EntityId entityId, Type componentType)
    {
        return components.HasComponent(entityId, componentType);
    }

    public object GetComponent(EntityId entityId, Type componentType)
    {
        return components.GetComponent(entityId, componentType);
    }

    public void SetComponent(EntityId entityId, Type componentType, object value)
    {
        components.SetComponent(entityId, componentType, value);
    }

    public void AddComponent(EntityId entityId, Type componentType, object value)
    {
        components.AddComponent(entityId, componentType, value);
    }

    public void RemoveComponent(EntityId entityId, Type componentType)
    {
        components.RemoveComponent(entityId, componentType);
    }

    public Query1Enumerable<T> Query<T>()
        where T : struct, IComponent
    {
        return queries.Query<T>();
    }

    public Query2Enumerable<T1, T2> Query<T1, T2>()
        where T1 : struct, IComponent
        where T2 : struct, IComponent
    {
        return queries.Query<T1, T2>();
    }

    public Query3Enumerable<T1, T2, T3> Query<T1, T2, T3>()
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
    {
        return queries.Query<T1, T2, T3>();
    }

    public Query4Enumerable<T1, T2, T3, T4> Query<T1, T2, T3, T4>()
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
    {
        return queries.Query<T1, T2, T3, T4>();
    }

    public Query5Enumerable<T1, T2, T3, T4, T5> Query<T1, T2, T3, T4, T5>()
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
        where T5 : struct, IComponent
    {
        return queries.Query<T1, T2, T3, T4, T5>();
    }

    public Query6Enumerable<T1, T2, T3, T4, T5, T6> Query<T1, T2, T3, T4, T5, T6>()
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
        where T5 : struct, IComponent
        where T6 : struct, IComponent
    {
        return queries.Query<T1, T2, T3, T4, T5, T6>();
    }

    public void Dispose()
    {
        storage.Clear();
        registry.Clear();
    }
}