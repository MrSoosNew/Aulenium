using Core.ECS.Components;

namespace Core.ECS.Components.Types
{
    public struct Hierarchy : IComponent
    {
        public EntityId Parent;
        public int Level;

        public Hierarchy(EntityId parent, int level)
        {
            Parent = parent;
            Level = level;
        }

        public static Hierarchy Default() => new(EntityId.None, 0);
    }
}