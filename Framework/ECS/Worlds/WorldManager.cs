using Core.ECS.Entities;
using Core.ECS.Worlds;
using Engine.ECS.Entities;
using Engine.ECS.Worlds;
using Engine.Events;

namespace Framework.ECS.Worlds
{
    public class WorldManager : IWorldManager
    {
        private readonly Dictionary<string, IWorld> worlds = new(StringComparer.OrdinalIgnoreCase);
        private IWorld activeWorld;

        public IWorld ActiveWorld => activeWorld;
        public IReadOnlyCollection<IWorld> Worlds => worlds.Values;

        public IWorld CreateWorld(string name)
        {
            return CreateWorld(name, new EntityDatabase());
        }

        public IWorld CreateWorld(string name, IEntityDatabase database)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                SystemEventService.Instance.Error("Имя мира не может быть пустым", EventCategory.ECS, "WorldManager.CreateWorld");

                return null;
            }

            if (worlds.TryGetValue(name, out IWorld? value))
            {
                SystemEventService.Instance.Warning($"Мир с именем '{name}' уже существует!", EventCategory.ECS, "WorldManager.CreateWorld");

                return value;
            }

            var world = new World(name, database);
            worlds.Add(name, world);

            activeWorld ??= world;

            SystemEventService.Instance.Message($"Мир '{name}' зарегистрирован в WorldManager", EventCategory.ECS, "WorldManager.CreateWorld");

            return world;
        }

        public bool SetActiveWorld(string name)
        {
            if (!worlds.TryGetValue(name, out var world))
            {
                SystemEventService.Instance.Warning($"Не удалось установить активный мир: мир '{name}' не найден", EventCategory.ECS, "WorldManager.SetActiveWorld");

                return false;
            }

            activeWorld = world;
            SystemEventService.Instance.Message($"Активный мир изменен на '{name}'", EventCategory.ECS, "WorldManager.SetActiveWorld");

            return true;
        }

        public bool TryGetWorld(string name, out IWorld world)
        {
            return worlds.TryGetValue(name, out world);
        }

        public bool HasWorld(string name)
        {
            return worlds.ContainsKey(name);
        }

        public bool DestroyWorld(string name)
        {
            if (!worlds.TryGetValue(name, out var world))
            {
                SystemEventService.Instance.Warning($"Нельзя удалить мир '{name}': он не существует", EventCategory.ECS, "WorldManager.DestroyWorld");

                return false;
            }

            if (activeWorld == world)
            {
                activeWorld = null;
                SystemEventService.Instance.Warning($"Активный мир '{name}' был уничтожен. ActiveWorld сброшен в null", EventCategory.ECS, "WorldManager.DestroyWorld");
            }

            worlds.Remove(name);
            world.Dispose();

            return true;
        }

        public void DestroyAllWorlds()
        {
            foreach (var world in worlds.Values)
            {
                world.Dispose();
            }

            worlds.Clear();
            activeWorld = null;
            SystemEventService.Instance.Message("Все миры были уничтожены в WorldManager", EventCategory.ECS, "WorldManager.DestroyAllWorlds");
        }

        public void Update(float deltaTime)
        {
            if (activeWorld == null)
                return;

                activeWorld.Update(deltaTime);
        }

        public void Dispose()
        {
            DestroyAllWorlds();
            SystemEventService.Instance.Message("WorldManager уничтожен", EventCategory.ECS, "WorldManager.Dispose");
        }
    }
}