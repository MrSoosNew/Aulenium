using Core.ECS;
using Core.Resource.Environments;
using Core.Resource.Loaders;

namespace Engine.ECS.Serializations
{
    public readonly record struct ComponentData
    {
        public readonly string Type;
        public readonly string Json;

        public ComponentData(string type, string json)
        {
            Type = type;
            Json = json;
        }
    }

    public readonly record struct EntityData
    {
        public readonly List<ComponentData> Components;

        public EntityData(List<ComponentData> components)
        {
            Components = components;
        }
    }

    public readonly record struct WorldData
    {
        public readonly string Name;
        public readonly List<EntityData> Entities;

        public WorldData(string name, List<EntityData> entities)
        {
            Name = name;
            Entities = entities;
        }
    }

    public sealed class WorldSerializer(IJsonLoader jsonLoader, IComponentNameMap nameMap)
    {
        public WorldData Serialize(World world)
        {
            var entities = new List<EntityData>();

            foreach (var entityId in world.Database.GetAllEntities())
            {
                var components = new List<ComponentData>();

                foreach (var type in world.Database.GetComponentTypes(entityId))
                {
                    if (!nameMap.TryGetName(type, out var typeName))
                        continue;

                    var component = world.Database.GetComponent(entityId, type);
                    var json = jsonLoader.Serialize(component);

                    components.Add(new ComponentData(typeName, json));
                }

                entities.Add(new EntityData(components));
            }

            return new WorldData(world.Key, entities);
        }

        public void Deserialize(World world, WorldData worldData)
        {
            world.SetName(worldData.Name);

            foreach (var entityData in worldData.Entities)
            {
                var entityId = world.Database.CreateEntity();

                foreach (var componentData in entityData.Components)
                {
                    // Пропуск неизвестных компонентов
                    if (!nameMap.TryResolve(componentData.Type, out var type))
                        continue;

                    var component = jsonLoader.Deserialize(componentData.Json, type);
                    world.Database.AddComponent(entityId, type, component);
                }
            }
        }
    }
}