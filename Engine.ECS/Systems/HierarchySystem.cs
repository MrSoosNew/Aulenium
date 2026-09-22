using Core.ECS.Components;
using Core.ECS.Entities;
using Core.ECS.Systems;

namespace Engine.ECS.Systems
{
    public class HierarchySystem(uint priority) : ISystem
    {
        public int Priority => (int)priority;

        public void Update(IEntityDatabase database, float deltaTime)
        {
            var entities = new List<(EntityId Id, Hierarchy Hierarchy)>();

            foreach (var id in database.Query<Hierarchy>())
            {
                var hierarchy = database.GetComponent<Hierarchy>(id);
                if (!hierarchy.Parent.IsNone)
                    entities.Add((id, hierarchy));
            }

            entities.Sort((a, b) => a.Hierarchy.Level.CompareTo(b.Hierarchy.Level));

            foreach (var (id, hierarchy) in entities)
            {
                bool validEntity = database.HasComponent<WorldTransform>(hierarchy.Parent) && database.HasComponent<WorldTransform>(id);
                if (!validEntity)
                    continue;

                ref var world = ref database.GetComponent<WorldTransform>(id);
                var parentWorld = database.GetComponent<WorldTransform>(hierarchy.Parent);

                world.Matrix *= parentWorld.Matrix;
            }
        }
    }
}