using Content.ECS.Components;
using Core.ECS.Entities;
using Core.ECS.Systems;
using Math.Matrix;

namespace Engine.ECS.Systems
{
    public class TransformSystem(uint priority) : ISystem
    {
        public int Priority => (int)priority;

        public void Update(IEntityDatabase database, float deltaTime)
        {
            var entities = new List<(EntityId Id, Transform Transform, Hierarchy? Hierarchy)>();

            foreach (var id in database.Query<Transform>())
            {
                var trans = database.GetComponent<Transform>(id);

                Hierarchy? hierarchy = null;
                if (database.HasComponent<Hierarchy>(id))
                    hierarchy = database.GetComponent<Hierarchy>(id);

                entities.Add((id, trans, hierarchy));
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
                    worldMatrix *= parentWorld.Matrix;
                }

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