using Core.ECS.Components;
using Core.ECS.Entities;

namespace Engine.ECS.Entities
{
    public class EntityBuilder(EntityId entity, IEntityDatabase entityDatabase) : IEntityBuilder
    {
        public IEntityBuilder With<T>(T component) where T : struct, IComponent
        {
            entityDatabase.AddComponent(entity, component);

            return this;
        }

        public EntityId Build() => entity;
    }
}