using Core.ECS;
using Core.Math.Utilities;

namespace Engine.ECS.Pools;

internal sealed class ComponentPool<T> : IComponentPool<T> where T : struct, IComponent
{
    private const int InitialCapacity = 64;
    private const int UnassignedIndex = -1;

    private T[] components = new T[InitialCapacity];
    private int[] indexToEntity = new int[InitialCapacity];
    private int[] entityToIndex = new int[InitialCapacity];
    private int count;

    public int Count => count;

    public ComponentPool()
    {
        Array.Fill(entityToIndex, UnassignedIndex);
    }

    public bool TryGetEntityId(int index, out int entityId)
    {
        if ((uint)index < (uint)count)
        {
            entityId = indexToEntity[index];
            return true;
        }

        entityId = 0;
        return false;
    }

    public void AssignComponent(int entityId, T component)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(entityId);

        EnsureSparseCapacity(entityId);

        int existingIndex = entityToIndex[entityId];
        if (existingIndex != UnassignedIndex)
        {
            components[existingIndex] = component;
            return;
        }

        EnsureDenseCapacity();

        int newIndex = count++;
        components[newIndex] = component;
        entityToIndex[entityId] = newIndex;
        indexToEntity[newIndex] = entityId;
    }

    public void SetComponent(int entityId, T component)
    {
        if (!HasComponent(entityId))
            ThrowMissingComponent(entityId);

        components[entityToIndex[entityId]] = component;
    }

    public ref T GetComponent(int entityId)
    {
        if (!HasComponent(entityId))
            ThrowMissingComponent(entityId);

        return ref components[entityToIndex[entityId]];
    }

    public object GetComponentObject(int entityId)
    {
        if (!HasComponent(entityId))
            ThrowMissingComponent(entityId);

        return components[entityToIndex[entityId]];
    }

    public bool HasComponent(int entityId)
    {
        return (uint)entityId < (uint)entityToIndex.Length
            && entityToIndex[entityId] != UnassignedIndex;
    }

    public void RemoveComponent(int entityId)
    {
        if (!HasComponent(entityId))
            return;

        int denseIndex = entityToIndex[entityId];
        int lastDenseIndex = count - 1;

        if (denseIndex != lastDenseIndex)
            SwapWithLast(denseIndex, lastDenseIndex);

        entityToIndex[entityId] = UnassignedIndex;
        count--;
    }

    public void ClearPool()
    {
        for (int i = 0; i < count; i++)
            entityToIndex[indexToEntity[i]] = UnassignedIndex;

        Array.Clear(components, 0, count);
        Array.Clear(indexToEntity, 0, count);

        count = 0;
    }

    public void AssignComponentObject(int entityId, object value)
    {
        if (value is not T typedComponent)
            throw new ArgumentException($"Ожидался компонент типа {typeof(T).Name}, получен {value?.GetType().Name ?? "null"}", nameof(value));

        AssignComponent(entityId, typedComponent);
    }

    public void SetComponentObject(int entityId, object value)
    {
        if (value is not T typedComponent) 
            throw new ArgumentException($"Ожидался компонент типа {typeof(T).Name}, получен {value?.GetType().Name ?? "null"}", nameof(value));

        SetComponent(entityId, typedComponent);
    }

    private void SwapWithLast(int denseIndex, int lastDenseIndex)
    {
        components[denseIndex] = components[lastDenseIndex];

        int lastEntityId = indexToEntity[lastDenseIndex];

        entityToIndex[lastEntityId] = denseIndex;
        indexToEntity[denseIndex] = lastEntityId;
    }

    private void EnsureSparseCapacity(int entityId)
    {
        if (entityId < entityToIndex.Length)
            return;

        int oldSize = entityToIndex.Length;
        int newSize = MathUtils.Max(entityId + 1, oldSize * 2);

        Array.Resize(ref entityToIndex, newSize);
        entityToIndex.AsSpan(oldSize, newSize - oldSize).Fill(UnassignedIndex);
    }

    private void EnsureDenseCapacity()
    {
        if (count < components.Length)
            return;

        int newCapacity = components.Length * 2;

        Array.Resize(ref components, newCapacity);
        Array.Resize(ref indexToEntity, newCapacity);
    }

    private static void ThrowMissingComponent(int entityId)
    {
        throw new ArgumentException($"Компонент {typeof(T).Name} отсутствует у сущности {entityId}", nameof(entityId));
    }
}