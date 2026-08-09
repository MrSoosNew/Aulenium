using Core.ECS.Components;

namespace Core.ECS.Types
{
    public static class ComponentType<T> where T : struct, IComponent
    {
        public static readonly int Id = ComponentTypeCounter.GetNextId();
    }
}