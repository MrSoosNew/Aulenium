using Core.ECS.Components;
using Core.ECS.Entities;

namespace Content.ECS.Components
{
    public struct Hierarchy(EntityId parent, int level) : IComponent
    {
        public EntityId Parent = parent;
        public int Level = level;
    }
}