namespace Core.ECS
{
    public interface IComponentPool
    {
        int Count { get; }
        bool HasComponent(int entityId);
        bool TryGetEntityId(int index, out int entityId);
        object GetComponentObject(int entityId);
        void AssignComponentObject(int entityId, object value);
        void SetComponentObject(int entityId, object value);
        void RemoveComponent(int entityId);
        void ClearPool();
    }

    public interface IComponentPool<T> : IComponentPool where T : struct, IComponent
    {
        ref T GetComponent(int entityId);
        void AssignComponent(int entityId, T component);
    }

    public interface IComponentPoolProvider
    {
        IComponentPool<T> GetPool<T>() where T : struct, IComponent;
        IComponentPool? GetPool(Type componentType);
        IComponentPool GetOrCreatePool(Type componentType);
    }
}