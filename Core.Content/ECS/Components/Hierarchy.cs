using Core.ECS.Entities;

namespace Core.ECS.Components
{
    public struct Hierarchy(EntityId parent, int level) : IComponent
    {
        public EntityId Parent = parent;
        public int Level = level;
    }
}