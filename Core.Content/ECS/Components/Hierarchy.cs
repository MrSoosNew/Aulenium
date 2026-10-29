using Core.ECS;

namespace Core.Content.ECS.Components
{
    public struct Hierarchy(EntityId parent, int level) : IComponent
    {
        public EntityId Parent = parent;
        public int Level = level;
    }
}