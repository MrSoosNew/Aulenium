namespace Core.ECS.Components
{
    public readonly struct Query1Enumerable<T> where T : struct, IComponent
    {
        private readonly ComponentPool<T> pool;

        public Query1Enumerable(ComponentPool<T> pool) => this.pool = pool;

        public Enumerator GetEnumerator() => new(pool);

        public ref struct Enumerator
        {
            private readonly ComponentPool<T> pool;
            private readonly ReadOnlySpan<int> entities;
            private int index;

            public Enumerator(ComponentPool<T> pool)
            {
                this.pool = pool;
                this.entities = pool.DenseEntities();
                this.index = -1;
            }

            public bool MoveNext() => ++index < entities.Length;

            public readonly (EntityId Id, T Component) Current
            {
                get
                {
                    int id = entities[index];
                    return (new EntityId(id), pool.GetComponent(id));
                }
            }
        }
    }

    public readonly struct Query2Enumerable<T1, T2>
        where T1 : struct, IComponent
        where T2 : struct, IComponent
    {
        private readonly ComponentPool<T1> pool1;
        private readonly ComponentPool<T2> pool2;

        public Query2Enumerable(ComponentPool<T1> pool1, ComponentPool<T2> pool2)
        {
            this.pool1 = pool1;
            this.pool2 = pool2;
        }

        public Enumerator GetEnumerator() => new(pool1, pool2);

        public ref struct Enumerator
        {
            private readonly ComponentPool<T1> pool1;
            private readonly ComponentPool<T2> pool2;
            private readonly ReadOnlySpan<int> entities;
            private int index;

            public Enumerator(ComponentPool<T1> pool1, ComponentPool<T2> pool2)
            {
                this.pool1 = pool1;
                this.pool2 = pool2;
                this.entities = pool1.DenseEntities();
                this.index = -1;
            }

            public bool MoveNext()
            {
                while (++index < entities.Length)
                {
                    if (pool2.HasComponent(entities[index]))
                        return true;
                }
                return false;
            }

            public readonly (EntityId Id, T1 C1, T2 C2) Current
            {
                get
                {
                    int id = entities[index];
                    return (new EntityId(id), pool1.GetComponent(id), pool2.GetComponent(id));
                }
            }
        }
    }

    public readonly struct Query3Enumerable<T1, T2, T3>
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
    {
        private readonly ComponentPool<T1> pool1;
        private readonly ComponentPool<T2> pool2;
        private readonly ComponentPool<T3> pool3;

        public Query3Enumerable(ComponentPool<T1> pool1, ComponentPool<T2> pool2, ComponentPool<T3> pool3)
        {
            this.pool1 = pool1;
            this.pool2 = pool2;
            this.pool3 = pool3;
        }

        public Enumerator GetEnumerator() => new(pool1, pool2, pool3);

        public ref struct Enumerator
        {
            private readonly ComponentPool<T1> pool1;
            private readonly ComponentPool<T2> pool2;
            private readonly ComponentPool<T3> pool3;
            private readonly ReadOnlySpan<int> entities;
            private int index;

            public Enumerator(ComponentPool<T1> pool1, ComponentPool<T2> pool2, ComponentPool<T3> pool3)
            {
                this.pool1 = pool1;
                this.pool2 = pool2;
                this.pool3 = pool3;
                this.entities = pool1.DenseEntities();
                this.index = -1;
            }

            public bool MoveNext()
            {
                while (++index < entities.Length)
                {
                    int id = entities[index];
                    if (pool2.HasComponent(id) && pool3.HasComponent(id))
                        return true;
                }
                return false;
            }

            public readonly (EntityId Id, T1 C1, T2 C2, T3 C3) Current
            {
                get
                {
                    int id = entities[index];
                    return (new EntityId(id), pool1.GetComponent(id), pool2.GetComponent(id), pool3.GetComponent(id));
                }
            }
        }
    }

    public readonly struct Query4Enumerable<T1, T2, T3, T4>
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
    {
        private readonly ComponentPool<T1> pool1;
        private readonly ComponentPool<T2> pool2;
        private readonly ComponentPool<T3> pool3;
        private readonly ComponentPool<T4> pool4;

        public Query4Enumerable(ComponentPool<T1> pool1, ComponentPool<T2> pool2, ComponentPool<T3> pool3, ComponentPool<T4> pool4)
        {
            this.pool1 = pool1;
            this.pool2 = pool2;
            this.pool3 = pool3;
            this.pool4 = pool4;
        }

        public Enumerator GetEnumerator() => new(pool1, pool2, pool3, pool4);

        public ref struct Enumerator
        {
            private readonly ComponentPool<T1> pool1;
            private readonly ComponentPool<T2> pool2;
            private readonly ComponentPool<T3> pool3;
            private readonly ComponentPool<T4> pool4;
            private readonly ReadOnlySpan<int> entities;
            private int index;

            public Enumerator(ComponentPool<T1> pool1, ComponentPool<T2> pool2, ComponentPool<T3> pool3, ComponentPool<T4> pool4)
            {
                this.pool1 = pool1;
                this.pool2 = pool2;
                this.pool3 = pool3;
                this.pool4 = pool4;
                this.entities = pool1.DenseEntities();
                this.index = -1;
            }

            public bool MoveNext()
            {
                while (++index < entities.Length)
                {
                    int id = entities[index];
                    if (pool2.HasComponent(id) && pool3.HasComponent(id) && pool4.HasComponent(id))
                        return true;
                }
                return false;
            }

            public readonly (EntityId Id, T1 C1, T2 C2, T3 C3, T4 C4) Current
            {
                get
                {
                    int id = entities[index];
                    return (new EntityId(id), pool1.GetComponent(id), pool2.GetComponent(id), pool3.GetComponent(id), pool4.GetComponent(id));
                }
            }
        }
    }
}