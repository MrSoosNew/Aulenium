namespace Core.ECS.Components
{
    public static class ComponentType<T> where T : struct, IComponent
    {
        public static readonly int Id = ComponentTypeCounter.GetNextId();
    }
}