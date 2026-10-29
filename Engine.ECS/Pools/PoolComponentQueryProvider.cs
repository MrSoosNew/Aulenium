using Core.ECS;
using Core.ECS.Queries;

namespace Engine.ECS.Pools;

internal sealed class PoolComponentQueryProvider : IComponentQueryProvider
{
    private readonly IComponentPoolProvider pools;

    public PoolComponentQueryProvider(IComponentPoolProvider pools)
    {
        this.pools = pools;
    }

    public Query1Enumerable<T> Query<T>()
        where T : struct, IComponent
    {
        return new Query1Enumerable<T>(pools.GetPool<T>());
    }

    public Query2Enumerable<T1, T2> Query<T1, T2>()
        where T1 : struct, IComponent
        where T2 : struct, IComponent
    {
        return new Query2Enumerable<T1, T2>(
            pools.GetPool<T1>(),
            pools.GetPool<T2>());
    }

    public Query3Enumerable<T1, T2, T3> Query<T1, T2, T3>()
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
    {
        return new Query3Enumerable<T1, T2, T3>(
            pools.GetPool<T1>(),
            pools.GetPool<T2>(),
            pools.GetPool<T3>());
    }

    public Query4Enumerable<T1, T2, T3, T4> Query<T1, T2, T3, T4>()
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
    {
        return new Query4Enumerable<T1, T2, T3, T4>(
            pools.GetPool<T1>(),
            pools.GetPool<T2>(),
            pools.GetPool<T3>(),
            pools.GetPool<T4>());
    }

    public Query5Enumerable<T1, T2, T3, T4, T5> Query<T1, T2, T3, T4, T5>()
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
        where T5 : struct, IComponent
    {
        return new Query5Enumerable<T1, T2, T3, T4, T5>(
            pools.GetPool<T1>(),
            pools.GetPool<T2>(),
            pools.GetPool<T3>(),
            pools.GetPool<T4>(),
            pools.GetPool<T5>());
    }

    public Query6Enumerable<T1, T2, T3, T4, T5, T6> Query<T1, T2, T3, T4, T5, T6>()
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
        where T5 : struct, IComponent
        where T6 : struct, IComponent
    {
        return new Query6Enumerable<T1, T2, T3, T4, T5, T6>(
            pools.GetPool<T1>(),
            pools.GetPool<T2>(),
            pools.GetPool<T3>(),
            pools.GetPool<T4>(),
            pools.GetPool<T5>(),
            pools.GetPool<T6>());
    }
}