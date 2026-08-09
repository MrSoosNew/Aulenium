using Core.ECS.Components;
using Math.Utilities;

namespace Core.ECS.Pools
{
    public class ComponentPool<T> : IComponentPool<T> where T : struct, IComponent
    {
        private const int InitialCapacity = 64;
        private const int UnassignedIndex = -1;

        private T[] components = new T[InitialCapacity];
        private int[] indexToEntity = new int[InitialCapacity];
        private int[] entityToIndex = new int[InitialCapacity];
        private int count = 0;

        public int Count => count;

        public ComponentPool()
        {
            Array.Fill(entityToIndex, UnassignedIndex);
        }

        public void AssignComponent(int entityId, T component)
        {
            EnsureSparseCapacity(entityId);

            if (IsComponentAssigned(entityId))
            {
                UpdateExistingComponent(entityId, component);
                return;
            }

            EnsureDenseCapacity();
            InsertNewComponent(entityId, component);
        }

        public ref T GetComponent(int entityId)
        {
            int denseIndex = entityToIndex[entityId];

            return ref components[denseIndex];
        }

        public bool HasComponent(int entityId)
        {
            return IsInSparseBounds(entityId) && IsComponentAssigned(entityId);
        }

        public void RemoveComponent(int entityId)
        {
            if (!HasComponent(entityId))
                return;

            int denseIndex = entityToIndex[entityId];
            int lastDenseIndex = count - 1;

            if (!ComponentPool<T>.IsLastDenseElement(denseIndex, lastDenseIndex))
                SwapWithLast(denseIndex, lastDenseIndex);

            UnassignEntity(entityId);
            count--;
        }

        public void ClearPool()
        {
            Array.Clear(components, 0, count);
            Array.Clear(indexToEntity, 0, count);
            Array.Fill(entityToIndex, UnassignedIndex);
            count = 0;
        }

        public ReadOnlySpan<int> DenseEntities()
        {
            return indexToEntity.AsSpan(0, count);
        }

        private bool IsInSparseBounds(int entityId) => entityId < entityToIndex.Length;

        private bool IsComponentAssigned(int entityId) => entityToIndex[entityId] != UnassignedIndex;

        private bool NeedsSparseExpansion(int entityId) => entityId >= entityToIndex.Length;

        private bool IsDenseFull() => count >= components.Length;

        private void UpdateExistingComponent(int entityId, T component)
        {
            int existingIndex = entityToIndex[entityId];
            components[existingIndex] = component;
        }

        private void InsertNewComponent(int entityId, T component)
        {
            int newIndex = count++;
            components[newIndex] = component;
            entityToIndex[entityId] = newIndex;
            indexToEntity[newIndex] = entityId;
        }

        private void SwapWithLast(int denseIndex, int lastDenseIndex)
        {
            components[denseIndex] = components[lastDenseIndex];
            int lastEntityId = indexToEntity[lastDenseIndex];

            entityToIndex[lastEntityId] = denseIndex;
            indexToEntity[denseIndex] = lastEntityId;
        }

        private void UnassignEntity(int entityId)
        {
            entityToIndex[entityId] = UnassignedIndex;
        }

        private void EnsureSparseCapacity(int entityId)
        {
            if (!NeedsSparseExpansion(entityId))
                return;

            int oldSize = entityToIndex.Length;
            int newSize = (int)MathUtils.Max(entityId + 1, oldSize * 2);

            Array.Resize(ref entityToIndex, newSize);
            entityToIndex.AsSpan(oldSize, newSize - oldSize).Fill(UnassignedIndex);
        }

        private void EnsureDenseCapacity()
        {
            if (!IsDenseFull())
                return;

            int newCapacity = components.Length * 2;
            Array.Resize(ref components, newCapacity);
            Array.Resize(ref indexToEntity, newCapacity);
        }

        private static bool IsLastDenseElement(int index, int lastIndex) => index == lastIndex;
    }
}