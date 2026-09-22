using Core.ECS.Components;
using Core.ECS.Entities;
using Core.ECS.Types;
using Core.Resources.Data.Environments;
using Core.Resources.Loaders;

namespace Engine.ECS.Serializations
{
    public readonly record struct ComponentData
    {
        public readonly string Type;
        public readonly object Data;

        public ComponentData(string type, object data)
        {
            Type = type;
            Data = data;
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

        public WorldData(List<EntityData> entities, string name = "Untitled")
        {
            Name = name;
            Entities = entities;
        }
    }

    public class WorldSerializer(IJsonLoader jsonLoader)
    {
        private readonly ComponentTypeRegistry registry = new();
        private bool isInitialized = false;

        public ComponentTypeRegistry Registry => registry;

        private void EnsureInitialized()
        {
            if (isInitialized) 
                return;

            ComponentTypeScanner.ScanInto(registry);

            isInitialized = true;
        }

        public WorldData Serialize(World world)
        {
            EnsureInitialized();

            var worldData = new WorldData([], world.Key);

            foreach (var entityId in world.Database.GetAllEntities())
            {
                var components = new List<ComponentData>();

                foreach (var type in registry.GetAllTypes())
                {
                    if (typeof(IRuntimeComponent).IsAssignableFrom(type))
                        continue;

                    if (!HasComponent(world.Database, entityId, type))
                        continue;

                    object component = GetComponent(world.Database, entityId, type);
                    string typeName = registry.GetName(type);

                    components.Add(new ComponentData(typeName, component));
                }

                worldData.Entities.Add(new EntityData(components));
            }

            return worldData;
        }

        public void Deserialize(World world, WorldData worldData)
        {
            EnsureInitialized();

            world.SetName(worldData.Name);

            foreach (var entityData in worldData.Entities)
            {
                var entityId = world.Database.CreateEntity();

                foreach (var componentData in entityData.Components)
                {
                    Type type = registry.Resolve(componentData.Type);

                    string dataJson = jsonLoader.Serialize(componentData.Data);
                    object component = jsonLoader.Deserialize(dataJson, type);

                    AddComponent(world.Database, entityId, type, component);
                }
            }
        }

        private static bool HasComponent(IEntityDatabase database, EntityId entityId, Type type)
        {
            var method = typeof(IEntityDatabase)
                .GetMethod("HasComponent")
                .MakeGenericMethod(type);

            return (bool)method.Invoke(database, [entityId]);
        }

        private static object GetComponent(IEntityDatabase database, EntityId entityId, Type type)
        {
            var method = typeof(IEntityDatabase)
                .GetMethod("GetComponent")
                .MakeGenericMethod(type);

            return method.Invoke(database, [entityId]);
        }

        private static void AddComponent(IEntityDatabase database, EntityId entityId, Type type, object component)
        {
            var method = typeof(IEntityDatabase)
                .GetMethod("AddComponent")
                .MakeGenericMethod(type);

            method.Invoke(database, [entityId, component]);
        }
    }
}