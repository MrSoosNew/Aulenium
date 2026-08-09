using Core.ECS.Components;
using Core.ECS.Pools;

namespace Core.ECS.Queries
{
    public static class QueryUtils
    {
        public static ReadOnlySpan<int> GetSmallestEntities<T1, T2>(
            ComponentPool<T1> p1, 
            ComponentPool<T2> p2)
            where T1 : struct, IComponent
            where T2 : struct, IComponent
        {
            return p1.Count <= p2.Count ? p1.DenseEntities() : p2.DenseEntities();
        }

        public static ReadOnlySpan<int> GetSmallestEntities<T1, T2, T3>(
            ComponentPool<T1> p1, 
            ComponentPool<T2> p2, 
            ComponentPool<T3> p3)
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
        {
            int min = p1.Count;
            var smallest = p1.DenseEntities();

            if (p2.Count < min) { min = p2.Count; smallest = p2.DenseEntities(); }
            if (p3.Count < min) smallest = p3.DenseEntities();

            return smallest;
        }

        public static ReadOnlySpan<int> GetSmallestEntities<T1, T2, T3, T4>(
            ComponentPool<T1> p1, 
            ComponentPool<T2> p2, 
            ComponentPool<T3> p3, 
            ComponentPool<T4> p4)
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent
        {
            int min = p1.Count;
            var smallest = p1.DenseEntities();

            if (p2.Count < min) { min = p2.Count; smallest = p2.DenseEntities(); }
            if (p3.Count < min) { min = p3.Count; smallest = p3.DenseEntities(); }
            if (p4.Count < min) smallest = p4.DenseEntities();

            return smallest;
        }

        public static ReadOnlySpan<int> GetSmallestEntities<T1, T2, T3, T4, T5>(
            ComponentPool<T1> p1, 
            ComponentPool<T2> p2, 
            ComponentPool<T3> p3, 
            ComponentPool<T4> p4, 
            ComponentPool<T5> p5)
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent
            where T5 : struct, IComponent
        {
            int min = p1.Count;
            var smallest = p1.DenseEntities();

            if (p2.Count < min) { min = p2.Count; smallest = p2.DenseEntities(); }
            if (p3.Count < min) { min = p3.Count; smallest = p3.DenseEntities(); }
            if (p4.Count < min) { min = p4.Count; smallest = p4.DenseEntities(); }
            if (p5.Count < min) smallest = p5.DenseEntities();

            return smallest;
        }

        public static ReadOnlySpan<int> GetSmallestEntities<T1, T2, T3, T4, T5, T6>(
            ComponentPool<T1> p1, 
            ComponentPool<T2> p2, 
            ComponentPool<T3> p3, 
            ComponentPool<T4> p4, 
            ComponentPool<T5> p5, 
            ComponentPool<T6> p6)
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent
            where T5 : struct, IComponent
            where T6 : struct, IComponent
        {
            int min = p1.Count;
            var smallest = p1.DenseEntities();

            if (p2.Count < min) { min = p2.Count; smallest = p2.DenseEntities(); }
            if (p3.Count < min) { min = p3.Count; smallest = p3.DenseEntities(); }
            if (p4.Count < min) { min = p4.Count; smallest = p4.DenseEntities(); }
            if (p5.Count < min) { min = p5.Count; smallest = p5.DenseEntities(); }
            if (p6.Count < min) smallest = p6.DenseEntities();

            return smallest;
        }
    }
}