namespace Core.ECS.Queries;

public readonly struct Query2Enumerable<T1, T2>(IComponentPool<T1> pool1, IComponentPool<T2> pool2)
    where T1 : struct, IComponent
    where T2 : struct, IComponent
{
    public Query2Enumerator<T1, T2> GetEnumerator()
    {
        return new Query2Enumerator<T1, T2>(pool1, pool2);
    }
}

public struct Query2Enumerator<T1, T2>
    where T1 : struct, IComponent
    where T2 : struct, IComponent
{
    private readonly IComponentPool<T1> pool1;
    private readonly IComponentPool<T2> pool2;

    private readonly IComponentPool primary;
    private readonly byte primaryIndex;
    private readonly int endIndex;

    private int index;
    private EntityId current;

    public Query2Enumerator(IComponentPool<T1> pool1, IComponentPool<T2> pool2)
    {
        this.pool1 = pool1;
        this.pool2 = pool2;

        if (pool1.Count <= pool2.Count)
        {
            primary = pool1;
            primaryIndex = 0;
        }
        else
        {
            primary = pool2;
            primaryIndex = 1;
        }

        endIndex = primary.Count;
        index = 0;
        current = EntityId.None;
    }

    public readonly EntityId Current => current;

    public bool MoveNext()
    {
        while (index < endIndex)
        {
            if (!primary.TryGetEntityId(index++, out int entityId))
                continue;

            bool matches = primaryIndex switch
            {
                0 => pool2.HasComponent(entityId),
                1 => pool1.HasComponent(entityId),
                _ => false
            };

            if (matches)
            {
                current = new EntityId(entityId);
                return true;
            }
        }

        current = EntityId.None;
        return false;
    }
}