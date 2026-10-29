using Core.ECS;

namespace Engine.ECS.Pools;

internal sealed class PoolComponentStore : IComponentStore
{
    private readonly EntityRegistryBase registry;
    private readonly ComponentPoolStorage storage;

    public PoolComponentStore(EntityRegistryBase registry, ComponentPoolStorage storage)
    {
        this.registry = registry;
        this.storage = storage;
    }

    public IEnumerable<Type> GetComponentTypes(EntityId entityId)
    {
        EnsureEntity(entityId);
        return storage.GetComponentTypes(entityId.Value);
    }

    public void AddComponent<T>(EntityId entityId, T component) where T : struct, IComponent
    {
        EnsureEntity(entityId);
        storage.Add(entityId.Value, component);
    }

    public void RemoveComponent<T>(EntityId entityId) where T : struct, IComponent
    {
        EnsureEntity(entityId);
        storage.Remove<T>(entityId.Value);
    }

    public bool HasComponent<T>(EntityId entityId) where T : struct, IComponent
    {
        EnsureEntity(entityId);
        return storage.Has<T>(entityId.Value);
    }

    public ref T GetComponent<T>(EntityId entityId) where T : struct, IComponent
    {
        EnsureEntity(entityId);
        return ref storage.Get<T>(entityId.Value);
    }

    public bool HasComponent(EntityId entityId, Type componentType)
    {
        EnsureEntity(entityId);
        return storage.Has(entityId.Value, componentType);
    }

    public object GetComponent(EntityId entityId, Type componentType)
    {
        EnsureEntity(entityId);
        return storage.Get(entityId.Value, componentType);
    }

    public void SetComponent(EntityId entityId, Type componentType, object value)
    {
        EnsureEntity(entityId);
        storage.Set(entityId.Value, componentType, value);
    }

    public void AddComponent(EntityId entityId, Type componentType, object value)
    {
        EnsureEntity(entityId);
        storage.Add(entityId.Value, componentType, value);
    }

    public void RemoveComponent(EntityId entityId, Type componentType)
    {
        EnsureEntity(entityId);
        storage.Remove(entityId.Value, componentType);
    }

    private void EnsureEntity(EntityId entityId)
    {
        if (!registry.IsEntityExists(entityId))
            throw new ArgumentException($"Сущность {entityId} не существует");
    }
}