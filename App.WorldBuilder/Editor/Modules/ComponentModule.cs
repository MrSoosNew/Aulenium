using App.WorldEditor.Editor.Models;
using Core.ECS;
using Core.Resource.Environments;
using Framework.Host;

namespace App.WorldEditor.Editor.Modules
{
    public class ComponentModule(EditorContext context, Action<string, LogLevel>? logger) : ModuleBase(context, logger)
    {
        private readonly IComponentNameMap componentRegistry =
            context.GetService<IComponentNameMap>(ConfiguratorKeys.ComponentNameMap);

        public List<ComponentModel>? GetEntityComponents(int entityId)
        {
            if (!TryGetWorldAndEntity(entityId, out var world, out var entity))
                return null;

            var componentTypes = world.Database.GetComponentTypes(entity).ToList();
            var components = new List<ComponentModel>();

            foreach (var componentType in componentTypes)
            {
                var componentData = world.Database.GetComponent(entity, componentType);
                var fields = ComponentReflectionUtils.GetFields(componentType, componentData);

                components.Add(new ComponentModel(componentType.Name, componentType, fields));
            }

            return components;
        }

        public List<Type> GetAvailableComponentTypes(int entityId)
        {
            if (!TryGetWorldAndEntity(entityId, out var world, out var entity))
                return [];

            return [.. componentRegistry.GetTypes()
                .Where(t => !world.Database.HasComponent(entity, t))
                .OrderBy(t => t.Name)];
        }

        public bool ChangeComponentValue(int entityId, string componentName, string fieldName, string stringValue)
        {
            if (!TryGetWorldAndEntity(entityId, out var world, out var entity))
            {
                LogError($"Не удалось изменить компонент: сущность Entity_{entityId} не найдена");
                return false;
            }

            try
            {
                var componentType = componentRegistry.Resolve(componentName);
                var component = world.Database.GetComponent(entity, componentType);

                if (!ComponentReflectionUtils.TrySetValue(component, fieldName, stringValue))
                {
                    LogWarning($"Не удалось преобразовать '{stringValue}' в тип поля '{fieldName}'");
                    return false;
                }

                world.Database.SetComponent(entity, componentType, component);
                LogInfo($"Изменено: Entity_{entityId}.{componentName}.{fieldName} = {stringValue}");
                return true;
            }
            catch (Exception ex)
            {
                LogError($"Ошибка изменения компонента: {ex.Message}");
                return false;
            }
        }

        public bool AddComponent(int entityId, Type componentType)
        {
            if (!TryGetWorldAndEntity(entityId, out var world, out var entity))
            {
                LogError($"Не удалось добавить компонент: сущность Entity_{entityId} не найдена");
                return false;
            }

            try
            {
                if (world.Database.HasComponent(entity, componentType))
                {
                    LogWarning($"Компонент {componentType.Name} уже добавлен к Entity_{entityId}");
                    return false;
                }

                var component = Activator.CreateInstance(componentType);
                world.Database.AddComponent(entity, componentType, component!);

                LogInfo($"Добавлен компонент {componentType.Name} к Entity_{entityId}");
                return true;
            }
            catch (Exception ex)
            {
                LogError($"Ошибка добавления компонента: {ex.Message}");
                return false;
            }
        }

        public bool RemoveComponent(int entityId, string componentName)
        {
            if (!TryGetWorldAndEntity(entityId, out var world, out var entity))
            {
                LogError($"Не удалось удалить компонент: сущность Entity_{entityId} не найдена");
                return false;
            }

            try
            {
                var componentType = componentRegistry.Resolve(componentName);
                world.Database.RemoveComponent(entity, componentType);

                LogInfo($"Удалён компонент {componentName} у Entity_{entityId}");
                return true;
            }
            catch (Exception ex)
            {
                LogError($"Ошибка удаления компонента: {ex.Message}");
                return false;
            }
        }

        public bool RemoveAllComponents(int entityId)
        {
            if (!TryGetWorldAndEntity(entityId, out var world, out var entity))
            {
                LogError($"Не удалось удалить компоненты: сущность Entity_{entityId} не найдена");
                return false;
            }

            try
            {
                var componentTypes = world.Database.GetComponentTypes(entity).ToList();
                if (componentTypes.Count == 0)
                {
                    LogWarning($"У сущности Entity_{entityId} нет компонентов");
                    return false;
                }

                foreach (var componentType in componentTypes)
                    world.Database.RemoveComponent(entity, componentType);

                LogInfo($"Удалено {componentTypes.Count} компонент(ов) у Entity_{entityId}");
                return true;
            }
            catch (Exception ex)
            {
                LogError($"Ошибка удаления компонентов: {ex.Message}");
                return false;
            }
        }

        private bool TryGetWorldAndEntity(int entityId, out World world, out EntityId entity)
        {
            world = Context.ActiveWorld!;
            entity = new EntityId(entityId);

            if (world == null)
                return false;

            return world.Database.IsEntityExists(entity);
        }
    }
}