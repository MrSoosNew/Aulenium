using Core.ECS.Components;
using Core.ECS.Components.Types;
using Core.ECS.Entities;
using Core.ECS.Systems;
using Math.Matrix;

namespace Engine.ECS.Systems
{
    public class TransformSystem : ISystem
    {
        private readonly uint priority;

        public int Priority => (int)priority;

        public TransformSystem(uint priority)
        {
            this.priority = priority;
        } 

        public void Update(IEntityDatabase database, float deltaTime)
        {
            var entities = new List<(EntityId Id, Transform Transform, Hierarchy? Hierarchy)>();

            foreach (var (id, transform) in database.Query<Transform>())
            {
                Hierarchy? hierarchy = null;
                if (database.HasComponent<Hierarchy>(id))
                {
                    hierarchy = database.GetComponent<Hierarchy>(id);
                }
                entities.Add((id, transform, hierarchy));
            }

            entities.Sort((a, b) =>
            {
                int levelA = a.Hierarchy?.Level ?? 0;
                int levelB = b.Hierarchy?.Level ?? 0;
                return levelA.CompareTo(levelB);
            });

            foreach (var (id, local, hierarchy) in entities)
            {
                Matrix4x4 worldMatrix =
                    Matrix4x4.CreateScale(local.Scale) *
                    Matrix4x4.CreateFromQuaternion(local.Rotation) *
                    Matrix4x4.CreateTranslation(local.Position);

                if (hierarchy != null && !hierarchy.Value.Parent.IsNone && database.HasComponent<WorldTransform>(hierarchy.Value.Parent))
                {
                    var parentWorld = database.GetComponent<WorldTransform>(hierarchy.Value.Parent);
                    worldMatrix = worldMatrix * parentWorld.Matrix;
                }

                if (database.HasComponent<WorldTransform>(id))
                {
                    ref var world = ref database.GetComponent<WorldTransform>(id);
                    world.Matrix = worldMatrix;
                }
                else
                {
                    database.AddComponent(id, new WorldTransform(worldMatrix));
                }
            }
        }
    }
}