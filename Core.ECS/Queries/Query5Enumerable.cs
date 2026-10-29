namespace Core.ECS.Queries;

public readonly struct Query5Enumerable<T1, T2, T3, T4, T5>(
    IComponentPool<T1> pool1,
    IComponentPool<T2> pool2,
    IComponentPool<T3> pool3,
    IComponentPool<T4> pool4,
    IComponentPool<T5> pool5)
    where T1 : struct, IComponent
    where T2 : struct, IComponent
    where T3 : struct, IComponent
    where T4 : struct, IComponent
    where T5 : struct, IComponent
{
    public Query5Enumerator<T1, T2, T3, T4, T5> GetEnumerator()
    {
        return new Query5Enumerator<T1, T2, T3, T4, T5>(pool1, pool2, pool3, pool4, pool5);
    }
}

public struct Query5Enumerator<T1, T2, T3, T4, T5>
    where T1 : struct, IComponent
    where T2 : struct, IComponent
    where T3 : struct, IComponent
    where T4 : struct, IComponent
    where T5 : struct, IComponent
{
    private readonly IComponentPool<T1> pool1;
    private readonly IComponentPool<T2> pool2;
    private readonly IComponentPool<T3> pool3;
    private readonly IComponentPool<T4> pool4;
    private readonly IComponentPool<T5> pool5;

    private readonly IComponentPool primary;
    private readonly byte primaryIndex;
    private readonly int endIndex;

    private int index;
    private EntityId current;

    public Query5Enumerator(
        IComponentPool<T1> pool1,
        IComponentPool<T2> pool2,
        IComponentPool<T3> pool3,
        IComponentPool<T4> pool4,
        IComponentPool<T5> pool5)
    {
        this.pool1 = pool1;
        this.pool2 = pool2;
        this.pool3 = pool3;
        this.pool4 = pool4;
        this.pool5 = pool5;

        int c1 = pool1.Count;
        int c2 = pool2.Count;
        int c3 = pool3.Count;
        int c4 = pool4.Count;
        int c5 = pool5.Count;

        if (c1 <= c2 && c1 <= c3 && c1 <= c4 && c1 <= c5)
        {
            primary = pool1;
            primaryIndex = 0;
        }
        else if (c2 <= c1 && c2 <= c3 && c2 <= c4 && c2 <= c5)
        {
            primary = pool2;
            primaryIndex = 1;
        }
        else if (c3 <= c1 && c3 <= c2 && c3 <= c4 && c3 <= c5)
        {
            primary = pool3;
            primaryIndex = 2;
        }
        else if (c4 <= c1 && c4 <= c2 && c4 <= c3 && c4 <= c5)
        {
            primary = pool4;
            primaryIndex = 3;
        }
        else
        {
            primary = pool5;
            primaryIndex = 4;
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
                0 => pool2.HasComponent(entityId) &&
                     pool3.HasComponent(entityId) &&
                     pool4.HasComponent(entityId) &&
                     pool5.HasComponent(entityId),
                1 => pool1.HasComponent(entityId) &&
                     pool3.HasComponent(entityId) &&
                     pool4.HasComponent(entityId) &&
                     pool5.HasComponent(entityId),
                2 => pool1.HasComponent(entityId) &&
                     pool2.HasComponent(entityId) &&
                     pool4.HasComponent(entityId) &&
                     pool5.HasComponent(entityId),
                3 => pool1.HasComponent(entityId) &&
                     pool2.HasComponent(entityId) &&
                     pool3.HasComponent(entityId) &&
                     pool5.HasComponent(entityId),
                4 => pool1.HasComponent(entityId) &&
                     pool2.HasComponent(entityId) &&
                     pool3.HasComponent(entityId) &&
                     pool4.HasComponent(entityId),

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