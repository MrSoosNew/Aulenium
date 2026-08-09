using Core.ECS.Components;

namespace Core.ECS.Pools
{
    public interface IComponentPool
    {
        public int Count { get; }
        public void RemoveComponent(int entityId);
        public void ClearPool();
    }

    public interface IComponentPool<T> : IComponentPool where T : struct, IComponent
    {
        public void AssignComponent(int entityId, T component);
        public ref T GetComponent(int entityId);
        public bool HasComponent(int entityId);
        public ReadOnlySpan<int> DenseEntities();
    }
}