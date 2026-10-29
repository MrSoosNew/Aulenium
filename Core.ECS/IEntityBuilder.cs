namespace Core.ECS
{
    public interface IEntityBuilder
    {
        IEntityBuilder With<T>(T component) where T : struct, IComponent;
        EntityId Build();
    }
}