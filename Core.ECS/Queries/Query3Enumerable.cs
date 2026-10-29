namespace Core.ECS.Queries;

public readonly struct Query3Enumerable<T1, T2, T3>(
    IComponentPool<T1> pool1,
    IComponentPool<T2> pool2,
    IComponentPool<T3> pool3)
    where T1 : struct, IComponent
    where T2 : struct, IComponent
    where T3 : struct, IComponent
{
    public Query3Enumerator<T1, T2, T3> GetEnumerator()
    {
        return new Query3Enumerator<T1, T2, T3>(pool1, pool2, pool3);
    }
}

public struct Query3Enumerator<T1, T2, T3>
    where T1 : struct, IComponent
    where T2 : struct, IComponent
    where T3 : struct, IComponent
{
    private readonly IComponentPool<T1> pool1;
    private readonly IComponentPool<T2> pool2;
    private readonly IComponentPool<T3> pool3;

    private readonly IComponentPool primary;
    private readonly byte primaryIndex;
    private readonly int endIndex;

    private int index;
    private EntityId current;

    public Query3Enumerator(
        IComponentPool<T1> pool1,
        IComponentPool<T2> pool2,
        IComponentPool<T3> pool3)
    {
        this.pool1 = pool1;
        this.pool2 = pool2;
        this.pool3 = pool3;

        int c1 = pool1.Count;
        int c2 = pool2.Count;
        int c3 = pool3.Count;

        if (c1 <= c2 && c1 <= c3)
        {
            primary = pool1;
            primaryIndex = 0;
        }
        else if (c2 <= c1 && c2 <= c3)
        {
            primary = pool2;
            primaryIndex = 1;
        }
        else
        {
            primary = pool3;
            primaryIndex = 2;
        }

        endIndex = primary.Count;
        index = 0;
        current = EntityId.None;
    }

    public EntityId Current => current;

    public bool MoveNext()
    {
        while (index < endIndex)
        {
            if (!primary.TryGetEntityId(index++, out int entityId))
                continue;

            bool matches = primaryIndex switch
            {
                0 => pool2.HasComponent(entityId) &&
                     pool3.HasComponent(entityId),
                1 => pool1.HasComponent(entityId) &&
                     pool3.HasComponent(entityId),
                2 => pool1.HasComponent(entityId) &&
                     pool2.HasComponent(entityId),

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