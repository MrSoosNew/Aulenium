using App.WorldEditor.ECS.Components;
using App.WorldEditor.ECS.Systems;
using App.WorldEditor.Editor.Models;
using App.WorldEditor.Inputs;
using Core.Content.ECS.Components;
using Core.ECS;
using Core.Math.Quaternions;
using Core.Math.Vectors;
using Core.Resource.Environments;
using Engine.ECS.Systems;
using Framework.Host.Plugins;

namespace App.WorldEditor.Editor.Modules
{
    public class WorldModule(
        EditorContext context,
        Action<string, LogLevel>? logger,
        RenderLoop renderLoop,
        IInputReader inputReader)
        : ModuleBase(context, logger)
    {
        public string? CurrentWorldKey => Context.CurrentWorldKey;

        public bool TryCreateWorld(string worldKey)
        {
            if (string.IsNullOrWhiteSpace(worldKey))
            {
                LogWarning("Имя мира не может быть пустым");
                return false;
            }

            try
            {
                CleanupPreviousWorld();

                var worldPlugin = Context.GetPlugin<WorldPlugin>();
                Context.CurrentWorldKey = worldKey;
                var world = worldPlugin.CreateWorld(worldKey, worldKey);

                SetupEditorWorld(world);
                renderLoop.Start();

                LogInfo($"Создан мир: {worldKey}");
                return true;
            }
            catch (Exception ex)
            {
                LogError($"Ошибка создания мира: {ex.Message}");
                return false;
            }
        }

        public bool TryLoadWorld(string worldKey)
        {
            try
            {
                var worldPlugin = Context.GetPlugin<WorldPlugin>();
                var world = worldPlugin.LoadWorld(worldKey);

                if (world == null)
                {
                    LogError($"Мир '{worldKey}' не найден");
                    return false;
                }

                CleanupPreviousWorld();

                Context.CurrentWorldKey = worldKey;
                worldPlugin.SetActiveWorld(worldKey);

                SetupEditorWorld(world);
                renderLoop.Start();

                LogInfo($"Загружен мир: {worldKey}");
                return true;
            }
            catch (Exception ex)
            {
                LogError($"Ошибка загрузки мира: {ex.Message}");
                return false;
            }
        }

        public bool TrySaveWorld()
        {
            if (CurrentWorldKey == null)
            {
                LogWarning("Нет активного мира для сохранения");
                return false;
            }

            try
            {
                var worldPlugin = Context.GetPlugin<WorldPlugin>();
                var world = worldPlugin.ActiveWorld;

                if (world == null)
                {
                    LogError("Нет активного мира для сохранения");
                    return false;
                }

                var removedEntities = RemoveEditorEntities(world);
                var success = worldPlugin.SaveWorld(CurrentWorldKey);
                RestoreEditorEntities(world, removedEntities);

                if (success)
                    LogInfo($"Сохранён мир: {CurrentWorldKey}");
                else
                    LogError($"Не удалось сохранить мир: {CurrentWorldKey}");

                return success;
            }
            catch (Exception ex)
            {
                LogError($"Ошибка сохранения мира: {ex.Message}");
                return false;
            }
        }

        public bool TrySaveWorldAs(string newWorldKey)
        {
            if (string.IsNullOrWhiteSpace(newWorldKey))
            {
                LogWarning("Имя мира не может быть пустым");
                return false;
            }

            try
            {
                var worldPlugin = Context.GetPlugin<WorldPlugin>();
                var world = worldPlugin.ActiveWorld;

                if (world == null)
                {
                    LogError("Нет активного мира для сохранения");
                    return false;
                }

                var removedEntities = RemoveEditorEntities(world);

                Context.CurrentWorldKey = newWorldKey;
                var success = worldPlugin.SaveWorldAs(newWorldKey);

                RestoreEditorEntities(world, removedEntities);

                if (success)
                    LogInfo($"Сохранён мир: {newWorldKey}");
                else
                    LogError($"Не удалось сохранить мир: {newWorldKey}");

                return success;
            }
            catch (Exception ex)
            {
                LogError($"Ошибка сохранения мира: {ex.Message}");
                return false;
            }
        }

        public void CloseWorld()
        {
            CleanupPreviousWorld();
            renderLoop.Stop();
            LogInfo("Мир закрыт");
        }

        private void CleanupPreviousWorld()
        {
            if (CurrentWorldKey == null)
                return;

            if (!Context.EditorCameras.TryGetValue(CurrentWorldKey, out var cameraId))
                return;

            var worldPlugin = Context.GetPlugin<WorldPlugin>();
            var world = worldPlugin.GetWorld(CurrentWorldKey);

            if (world != null && world.Database.IsEntityExists(cameraId))
            {
                world.Database.DestroyEntity(cameraId);
            }

            Context.EditorCameras.Remove(CurrentWorldKey);
        }

        private void SetupEditorWorld(World world)
        {
            if (Context.EditorCameras.ContainsKey(world.Key))
                return;

            world.AddSystem(new OrbitCameraControlSystem(inputReader, priority: 1));
            world.AddSystem(new TransformSystem(priority: 2));
            world.AddSystem(new HierarchySystem(priority: 3));
            world.AddSystem(new CameraSystem(priority: 4));

            CreateEditorCamera(world);
        }

        private void CreateEditorCamera(World world)
        {
            if (Context.EditorCameras.ContainsKey(world.Key))
            {
                LogWarning($"Камера для мира '{world.Key}' уже существует");
                return;
            }

            var cameraEntity = world.CreateEntity();

            var transform = new Transform(new Vector3(0, 5, 5), Quaternion.Identity, Vector3.One);
            var camera = new Camera(60f, 0.1f, 1000f);
            var orbitController = new OrbitCameraController(0.005f, 1f, 100f, 0.1f, 0.01f, 89f);

            world.Database.AddComponent(cameraEntity, transform);
            world.Database.AddComponent(cameraEntity, camera);
            world.Database.AddComponent(cameraEntity, orbitController);
            world.Database.AddComponent(cameraEntity, new ActiveCamera());

            Context.EditorCameras[world.Key] = cameraEntity;
        }

        private List<(EntityId Id, Dictionary<Type, object> Components)> RemoveEditorEntities(World world)
        {
            var removed = new List<(EntityId Id, Dictionary<Type, object> Components)>();

            if (!Context.EditorCameras.TryGetValue(world.Key, out var cameraId))
                return removed;

            if (!world.Database.IsEntityExists(cameraId))
                return removed;

            var components = new Dictionary<Type, object>();
            var componentTypes = world.Database.GetComponentTypes(cameraId);

            foreach (var componentType in componentTypes)
            {
                var component = world.Database.GetComponent(cameraId, componentType);
                components[componentType] = component;
            }

            removed.Add((cameraId, components));
            world.Database.DestroyEntity(cameraId);

            return removed;
        }

        private void RestoreEditorEntities(World world, List<(EntityId Id, Dictionary<Type, object> Components)> removed)
        {
            foreach (var (_, components) in removed)
            {
                var entityId = world.CreateEntity();

                foreach (var (componentType, component) in components)
                    world.Database.AddComponent(entityId, componentType, component);

                Context.EditorCameras[world.Key] = entityId;
            }
        }
    }
}