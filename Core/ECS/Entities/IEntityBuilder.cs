using Core.ECS.Components;

namespace Core.ECS.Entities
{
    public interface IEntityBuilder
    {
        IEntityBuilder With<T>(T component) where T : struct, IComponent;
        EntityId Build();
    }
}