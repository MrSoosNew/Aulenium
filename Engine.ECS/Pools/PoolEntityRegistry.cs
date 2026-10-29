using Core.ECS;

namespace Engine.ECS.Pools;

internal sealed class PoolEntityRegistry : EntityRegistryBase
{
    private readonly ComponentPoolStorage storage;

    public PoolEntityRegistry(ComponentPoolStorage storage)
    {
        this.storage = storage;
    }

    protected override void OnEntityDestroyed(EntityId entityId)
    {
        storage.RemoveEntity(entityId.Value);
    }
}