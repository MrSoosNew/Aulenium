using App.WorldEditor.Editor.Models;
using Core.ECS;

namespace App.WorldEditor.Editor.Modules
{
    public class EntityModule(EditorContext context, Action<string, LogLevel>? logger, EntityClipboard clipboard) : ModuleBase(context, logger)
    {
        public List<EntityModel> GetHierarchy()
        {
            var world = Context.ActiveWorld;
            if (world == null)
                return [];

            var entities = new List<EntityModel>();

            foreach (var entityId in world.Database.GetAllEntities())
            {
                var componentTypes = world.Database.GetComponentTypes(entityId).ToList();
                var components = componentTypes.Select(t => t.Name).ToList();

                entities.Add(new EntityModel(entityId.Value, components));
            }

            return entities;
        }

        public int? CreateEntity()
        {
            var world = Context.ActiveWorld;
            if (world == null)
            {
                LogError("Нет активного мира для создания сущности");
                return null;
            }

            var entityId = world.CreateEntity();
            LogInfo($"Создана сущность: Entity_{entityId.Value}");
            return entityId.Value;
        }

        public bool DeleteEntities(List<int> entityIds)
        {
            var world = Context.ActiveWorld;
            if (world == null)
            {
                LogError("Нет активного мира для удаления сущностей");
                return false;
            }

            if (entityIds.Count == 0)
            {
                LogWarning("Нет выбранных сущностей для удаления");
                return false;
            }

            var cameraId = GetEditorCameraId(world.Key);
            var deletedCount = 0;

            foreach (var id in entityIds)
            {
                var entityId = new EntityId(id);

                if (!cameraId.IsNone && cameraId == entityId)
                {
                    LogWarning("Нельзя удалить системную сущность редактора");
                    continue;
                }

                if (!world.Database.IsEntityExists(entityId))
                    continue;

                world.Database.DestroyEntity(entityId);
                deletedCount++;
            }

            LogInfo($"Удалено сущностей: {deletedCount}");
            return true;
        }

        public bool CopyEntities(List<int> entityIds)
        {
            var world = Context.ActiveWorld;
            if (world == null)
                return false;

            if (entityIds.Count == 0)
                return false;

            var cameraId = GetEditorCameraId(world.Key);
            var copiedEntities = new List<Dictionary<Type, object>>();

            foreach (var id in entityIds)
            {
                var entity = new EntityId(id);

                // Не копируем камеру редактора
                if (!cameraId.IsNone && cameraId == entity)
                    continue;

                if (!world.Database.IsEntityExists(entity))
                    continue;

                var componentTypes = world.Database.GetComponentTypes(entity).ToList();
                var components = new Dictionary<Type, object>();

                foreach (var componentType in componentTypes)
                {
                    var component = world.Database.GetComponent(entity, componentType);
                    components[componentType] = component;
                }

                copiedEntities.Add(components);
            }

            if (copiedEntities.Count == 0)
                return false;

            clipboard.Set(copiedEntities);
            LogInfo($"Скопировано сущностей: {copiedEntities.Count}");
            return true;
        }

        public bool PasteEntities()
        {
            var world = Context.ActiveWorld;
            if (world == null)
            {
                LogError("Нет активного мира для вставки сущностей");
                return false;
            }

            if (clipboard.IsEmpty)
            {
                LogWarning("Буфер обмена пуст");
                return false;
            }

            var pastedCount = 0;

            foreach (var components in clipboard.GetEntities())
            {
                var newEntityId = world.CreateEntity();

                foreach (var (componentType, component) in components)
                    world.Database.AddComponent(newEntityId, componentType, component);

                pastedCount++;
            }

            LogInfo($"Вставлено сущностей: {pastedCount}");
            return true;
        }

        private EntityId GetEditorCameraId(string worldKey)
        {
            return Context.EditorCameras.TryGetValue(worldKey, out var cameraId)
                ? cameraId
                : EntityId.None;
        }
    }
}