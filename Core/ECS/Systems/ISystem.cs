using Core.ECS.Entities;

namespace Core.ECS.Systems
{
    public interface ISystem
    {
        int Priority { get; }
        void Update(IEntityDatabase database, float deltaTime);
    }
}