namespace Core.ECS
{
    public interface ISystem
    {
        int Priority { get; }
        void Update(IEntityDatabase database, float deltaTime);
    }
}