using Core.ECS.Components;
using Core.ECS.Entities;
using Core.ECS.Systems;
using Core.Math.Matrix;

namespace Engine.ECS.Systems
{
    public class TransformSystem(uint priority) : ISystem
    {
        public int Priority => (int)priority;

        public void Update(IEntityDatabase database, float deltaTime)
        {
            foreach (var id in database.Query<Transform>())
            {
                var local = database.GetComponent<Transform>(id);
                var scale = Matrix4x4.CreateScale(local.Scale);
                var rotation = Matrix4x4.CreateFromQuaternion(local.Rotation);
                var translation = Matrix4x4.CreateTranslation(local.Position);

                var worldMatrix = scale * rotation * translation;

                if (database.HasComponent<WorldTransform>(id))
                {
                    ref var world = ref database.GetComponent<WorldTransform>(id);
                    world.Matrix = worldMatrix;
                }
                else
                    database.AddComponent(id, new WorldTransform(worldMatrix));
            }
        }
    }
}