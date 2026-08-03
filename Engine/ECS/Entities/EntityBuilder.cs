using Core.ECS.Components;
using Core.ECS.Entities;

namespace Engine.ECS.Entities
{
    public class EntityBuilder : IEntityBuilder
    {
        private readonly EntityId entityId;
        private readonly IEntityDatabase registry;

        public EntityBuilder(EntityId entity, IEntityDatabase entityDatabase)
        {
            entityId = entity;
            this.registry = entityDatabase;
        }

        public IEntityBuilder With<T>(T component) where T : struct, IComponent
        {
            registry.AddComponent(entityId, component);

            return this;
        }

        public EntityId Build() => entityId;
    }
}