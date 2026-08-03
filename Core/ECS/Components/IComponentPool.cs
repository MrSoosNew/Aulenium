namespace Core.ECS.Components
{
    public interface IComponentPool
    {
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