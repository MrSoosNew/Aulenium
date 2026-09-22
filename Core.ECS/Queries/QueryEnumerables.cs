using Core.ECS.Components;
using Core.ECS.Entities;
using Core.ECS.Pools;

namespace Core.ECS.Queries
{
    public readonly struct Query1Enumerable<T>(ComponentPool<T> pool)
        where T : struct, IComponent
    {
        public Enumerator GetEnumerator() => new(pool);

        public ref struct Enumerator(ComponentPool<T> pool)
        {
            private readonly ReadOnlySpan<int> entities = pool.DenseEntities();
            private int index = -1;

            public bool MoveNext() => ++index < entities.Length;

            public readonly EntityId Current => new(entities[index]);
        }
    }

    public readonly struct Query2Enumerable<T1, T2>(ComponentPool<T1> pool1, ComponentPool<T2> pool2)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
    {
        public Enumerator GetEnumerator() => new(pool1, pool2);

        public ref struct Enumerator(ComponentPool<T1> pool1, ComponentPool<T2> pool2)
        {
            private readonly ReadOnlySpan<int> entities = QueryUtils.GetSmallestEntities(pool1, pool2);
            private int index = -1;

            public bool MoveNext()
            {
                while (++index < entities.Length)
                {
                    int id = entities[index];
                    if (pool1.HasComponent(id) && pool2.HasComponent(id))
                        return true;
                }
                return false;
            }

            public readonly EntityId Current => new(entities[index]);
        }
    }

    public readonly struct Query3Enumerable<T1, T2, T3>(
        ComponentPool<T1> pool1,
        ComponentPool<T2> pool2,
        ComponentPool<T3> pool3)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
    {
        public Enumerator GetEnumerator() => new(pool1, pool2, pool3);

        public ref struct Enumerator(ComponentPool<T1> pool1, ComponentPool<T2> pool2, ComponentPool<T3> pool3)
        {
            private readonly ReadOnlySpan<int> entities = QueryUtils.GetSmallestEntities(pool1, pool2, pool3);
            private int index = -1;

            public bool MoveNext()
            {
                while (++index < entities.Length)
                {
                    int id = entities[index];
                    if (pool1.HasComponent(id) && pool2.HasComponent(id) && pool3.HasComponent(id))
                        return true;
                }
                return false;
            }

            public readonly EntityId Current => new(entities[index]);
        }
    }

    public readonly struct Query4Enumerable<T1, T2, T3, T4>(
        ComponentPool<T1> pool1,
        ComponentPool<T2> pool2,
        ComponentPool<T3> pool3,
        ComponentPool<T4> pool4)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
    {
        public Enumerator GetEnumerator() => new(pool1, pool2, pool3, pool4);

        public ref struct Enumerator(
            ComponentPool<T1> pool1,
            ComponentPool<T2> pool2,
            ComponentPool<T3> pool3,
            ComponentPool<T4> pool4)
        {
            private readonly ReadOnlySpan<int> entities = QueryUtils.GetSmallestEntities(pool1, pool2, pool3, pool4);
            private int index = -1;

            public bool MoveNext()
            {
                while (++index < entities.Length)
                {
                    int id = entities[index];
                    if (pool1.HasComponent(id) &&
                        pool2.HasComponent(id) &&
                        pool3.HasComponent(id) &&
                        pool4.HasComponent(id))
                        return true;
                }
                return false;
            }

            public readonly EntityId Current => new(entities[index]);
        }
    }

    public readonly struct Query5Enumerable<T1, T2, T3, T4, T5>(
        ComponentPool<T1> pool1,
        ComponentPool<T2> pool2,
        ComponentPool<T3> pool3,
        ComponentPool<T4> pool4,
        ComponentPool<T5> pool5)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
        where T5 : struct, IComponent
    {
        public Enumerator GetEnumerator() => new(pool1, pool2, pool3, pool4, pool5);

        public ref struct Enumerator(
            ComponentPool<T1> pool1,
            ComponentPool<T2> pool2,
            ComponentPool<T3> pool3,
            ComponentPool<T4> pool4,
            ComponentPool<T5> pool5)
        {
            private readonly ReadOnlySpan<int> entities = QueryUtils.GetSmallestEntities(pool1, pool2, pool3, pool4, pool5);
            private int index = -1;

            public bool MoveNext()
            {
                while (++index < entities.Length)
                {
                    int id = entities[index];
                    if (pool1.HasComponent(id) &&
                        pool2.HasComponent(id) &&
                        pool3.HasComponent(id) &&
                        pool4.HasComponent(id) &&
                        pool5.HasComponent(id))
                        return true;
                }
                return false;
            }

            public readonly EntityId Current => new(entities[index]);
        }
    }

    public readonly struct Query6Enumerable<T1, T2, T3, T4, T5, T6>(
        ComponentPool<T1> pool1,
        ComponentPool<T2> pool2,
        ComponentPool<T3> pool3,
        ComponentPool<T4> pool4,
        ComponentPool<T5> pool5,
        ComponentPool<T6> pool6)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
        where T5 : struct, IComponent
        where T6 : struct, IComponent
    {
        public Enumerator GetEnumerator() => new(pool1, pool2, pool3, pool4, pool5, pool6);

        public ref struct Enumerator(
            ComponentPool<T1> pool1,
            ComponentPool<T2> pool2,
            ComponentPool<T3> pool3,
            ComponentPool<T4> pool4,
            ComponentPool<T5> pool5,
            ComponentPool<T6> pool6)
        {
            private readonly ReadOnlySpan<int> entities = QueryUtils.GetSmallestEntities(pool1, pool2, pool3, pool4, pool5, pool6);
            private int index = -1;

            public bool MoveNext()
            {
                while (++index < entities.Length)
                {
                    int id = entities[index];
                    if (pool1.HasComponent(id) &&
                        pool2.HasComponent(id) &&
                        pool3.HasComponent(id) &&
                        pool4.HasComponent(id) &&
                        pool5.HasComponent(id) &&
                        pool6.HasComponent(id))
                        return true;
                }
                return false;
            }

            public readonly EntityId Current => new(entities[index]);
        }
    }
}