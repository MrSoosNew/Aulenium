namespace Core.ECS.Queries;

public readonly struct Query1Enumerable<T>(IComponentPool<T> pool)
    where T : struct, IComponent
{
    public Query1Enumerator<T> GetEnumerator()
    {
        return new Query1Enumerator<T>(pool);
    }
}

public struct Query1Enumerator<T>(IComponentPool<T> pool)
    where T : struct, IComponent
{
    private readonly int endIndex = pool.Count;

    private int index = 0;
    private EntityId current = EntityId.None;

    public readonly EntityId Current => current;

    public bool MoveNext()
    {
        while (index < endIndex)
        {
            if (pool.TryGetEntityId(index++, out int entityId))
            {
                current = new EntityId(entityId);
                return true;
            }
        }

        current = EntityId.None;
        return false;
    }
}