using System.Collections.Concurrent;
using Core.ECS;

namespace Engine.ECS.Pools;

internal sealed class ComponentPoolStorage : IComponentPoolProvider
{
    private const int InitialCapacity = 32;

    private readonly IComponentTypeTable typeTable;
    private readonly ConcurrentDictionary<Type, int> typeIdCache = new();
    private IComponentPool[] pools = new IComponentPool[InitialCapacity];

    public ComponentPoolStorage(IComponentTypeTable typeTable)
    {
        this.typeTable = typeTable ?? throw new ArgumentNullException(nameof(typeTable));
    }

    public IComponentPool<T> GetPool<T>() where T : struct, IComponent
    {
        int typeId = GetOrRegisterTypeId<T>();

        EnsureCapacity(typeId);

        var pool = (IComponentPool<T>?)pools[typeId];

        if (pool is null)
        {
            pool = new ComponentPool<T>();
            pools[typeId] = pool;
        }

        return pool;
    }

    public IComponentPool? GetPool(Type componentType)
    {
        if (!TryGetCachedTypeId(componentType, out int typeId))
            return null;

        if (typeId >= pools.Length)
            return null;

        return pools[typeId];
    }

    public IComponentPool GetOrCreatePool(Type componentType)
    {
        int typeId = GetOrRegisterTypeId(componentType);

        EnsureCapacity(typeId);

        var pool = pools[typeId];

        if (pool is null)
        {
            pool = CreatePool(componentType);
            pools[typeId] = pool;
        }

        return pool;
    }

    public void Add<T>(int entityId, T component) where T : struct, IComponent
    {
        GetPool<T>().AssignComponent(entityId, component);
    }

    public void Remove<T>(int entityId) where T : struct, IComponent
    {
        if (!TryGetCachedTypeId<T>(out int typeId))
            return;

        if (typeId >= pools.Length)
            return;

        pools[typeId]?.RemoveComponent(entityId);
    }

    public bool Has<T>(int entityId) where T : struct, IComponent
    {
        if (!TryGetCachedTypeId<T>(out int typeId))
            return false;

        if (typeId >= pools.Length)
            return false;

        return pools[typeId]?.HasComponent(entityId) == true;
    }

    public ref T Get<T>(int entityId) where T : struct, IComponent
    {
        if (!TryGetCachedTypeId<T>(out int typeId))
            ThrowMissingPool(typeof(T));

        var pool = (IComponentPool<T>?)pools[typeId];

        if (pool is null)
            ThrowMissingPool(typeof(T));

        return ref pool.GetComponent(entityId);
    }

    public bool Has(int entityId, Type componentType)
    {
        return GetPool(componentType)?.HasComponent(entityId) == true;
    }

    public object Get(int entityId, Type componentType)
    {
        return GetPoolOrThrow(componentType).GetComponentObject(entityId);
    }

    public void Set(int entityId, Type componentType, object value)
    {
        GetPoolOrThrow(componentType).SetComponentObject(entityId, value);
    }

    public void Add(int entityId, Type componentType, object value)
    {
        GetOrCreatePool(componentType).AssignComponentObject(entityId, value);
    }

    public void Remove(int entityId, Type componentType)
    {
        GetPool(componentType)?.RemoveComponent(entityId);
    }

    public void RemoveEntity(int entityId)
    {
        for (int i = 0; i < pools.Length; i++)
            pools[i]?.RemoveComponent(entityId);
    }

    public IEnumerable<Type> GetComponentTypes(int entityId)
    {
        for (int i = 0; i < pools.Length; i++)
        {
            var pool = pools[i];

            if (pool is not null && pool.HasComponent(entityId))
            {
                var type = typeTable.GetType(i);

                if (type is not null)
                    yield return type;
            }
        }
    }

    public void Clear()
    {
        for (int i = 0; i < pools.Length; i++)
            pools[i]?.ClearPool();
    }

    private int GetOrRegisterTypeId<T>() where T : struct, IComponent
    {
        var type = typeof(T);

        if (typeIdCache.TryGetValue(type, out int id))
            return id;

        id = typeTable.GetOrRegister(type);
        typeIdCache.TryAdd(type, id);

        return id;
    }

    private int GetOrRegisterTypeId(Type type)
    {
        if (typeIdCache.TryGetValue(type, out int id))
            return id;

        id = typeTable.GetOrRegister(type);
        typeIdCache.TryAdd(type, id);

        return id;
    }

    private bool TryGetCachedTypeId<T>(out int typeId) where T : struct, IComponent
    {
        var type = typeof(T);

        if (typeIdCache.TryGetValue(type, out typeId))
            return true;

        if (!typeTable.TryGetId(type, out typeId))
            return false;

        typeIdCache.TryAdd(type, typeId);
        return true;
    }

    private bool TryGetCachedTypeId(Type type, out int typeId)
    {
        if (typeIdCache.TryGetValue(type, out typeId))
            return true;

        if (!typeTable.TryGetId(type, out typeId))
            return false;

        typeIdCache.TryAdd(type, typeId);
        return true;
    }

    private IComponentPool GetPoolOrThrow(Type componentType)
    {
        var pool = GetPool(componentType);

        if (pool is null)
            ThrowMissingPool(componentType);

        return pool!;
    }

    private void EnsureCapacity(int requiredTypeId)
    {
        if (requiredTypeId < pools.Length)
            return;

        int newCapacity = Math.Max(requiredTypeId + 1, pools.Length * 2);

        Array.Resize(ref pools, newCapacity);
    }

    private static IComponentPool CreatePool(Type componentType)
    {
        var poolType = typeof(ComponentPool<>).MakeGenericType(componentType);

        return (IComponentPool)Activator.CreateInstance(poolType, nonPublic: true)!;
    }

    private static void ThrowMissingPool(Type componentType)
    {
        throw new ArgumentException($"Компонент {componentType.Name} не зарегистрирован", nameof(componentType));
    }
}