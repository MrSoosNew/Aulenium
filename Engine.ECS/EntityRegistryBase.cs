using Core.ECS;

namespace Engine.ECS;

public abstract class EntityRegistryBase : IEntityRegistry
{
    private readonly EntityIdAllocator allocator = new();

    public EntityId CreateEntity()
    {
        return allocator.Create();
    }

    public void DestroyEntity(EntityId entityId)
    {
        allocator.EnsureExists(entityId);
        OnEntityDestroyed(entityId);
        allocator.Destroy(entityId);
    }

    public bool IsEntityExists(EntityId entityId)
    {
        return allocator.Exists(entityId);
    }

    public IEnumerable<EntityId> GetAllEntities()
    {
        return allocator.GetAll();
    }

    public void Clear()
    {
        allocator.Clear();
    }

    protected abstract void OnEntityDestroyed(EntityId entityId);
}