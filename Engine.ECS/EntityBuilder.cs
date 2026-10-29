using Core.ECS;

namespace Engine.ECS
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