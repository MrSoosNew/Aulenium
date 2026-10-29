using App.WorldEditor.Editor.Controllers;
using App.WorldEditor.Editor.Modules;

namespace App.WorldEditor.Editor.Binders
{
    public class ComponentBinder : IControlBinder
    {
        private readonly ComponentModule componentModule;
        private readonly InspectorController inspectorController;

        public event Action<int>? EntityChanged;

        public ComponentBinder(
            ComponentModule componentModule,
            InspectorController inspectorController)
        {
            this.componentModule = componentModule ?? throw new ArgumentNullException(nameof(componentModule));
            this.inspectorController = inspectorController ?? throw new ArgumentNullException(nameof(inspectorController));
        }

        public void BindAll()
        {
            inspectorController.ValueChanged += OnComponentValueChanged;
            inspectorController.AddRequested += OnComponentAdded;
            inspectorController.RemoveRequested += OnComponentRemoved;
            inspectorController.RemoveAllRequested += OnAllComponentsRemoved;
        }

        public void ShowEntity(int entityId)
        {
            var components = componentModule.GetEntityComponents(entityId);
            if (components == null)
            {
                inspectorController.Clear();
                return;
            }

            inspectorController.ShowEntity(entityId, components);

            var availableTypes = componentModule.GetAvailableComponentTypes(entityId);
            inspectorController.SetAvailableComponentTypes(availableTypes);
        }

        public void RefreshInspectorValues()
        {
            var entityId = inspectorController.GetSelectedEntityId();
            if (entityId < 0)
                return;

            var components = componentModule.GetEntityComponents(entityId);
            if (components == null)
                return;

            inspectorController.UpdateValues(components);
        }

        public void Clear()
        {
            inspectorController.Clear();
        }

        private void OnComponentValueChanged(string componentName, string fieldName, string stringValue)
        {
            var entityId = inspectorController.GetSelectedEntityId();
            if (entityId < 0)
                return;

            componentModule.ChangeComponentValue(entityId, componentName, fieldName, stringValue);
            ShowEntity(entityId);
        }

        private void OnComponentAdded(Type componentType)
        {
            var entityId = inspectorController.GetSelectedEntityId();
            if (entityId < 0)
                return;

            if (componentModule.AddComponent(entityId, componentType))
            {
                ShowEntity(entityId);
                EntityChanged?.Invoke(entityId);
            }
        }

        private void OnComponentRemoved(string componentName)
        {
            var entityId = inspectorController.GetSelectedEntityId();
            if (entityId < 0)
                return;

            if (componentModule.RemoveComponent(entityId, componentName))
            {
                ShowEntity(entityId);
                EntityChanged?.Invoke(entityId);
            }
        }

        private void OnAllComponentsRemoved()
        {
            var entityId = inspectorController.GetSelectedEntityId();
            if (entityId < 0)
                return;

            if (componentModule.RemoveAllComponents(entityId))
            {
                ShowEntity(entityId);
                EntityChanged?.Invoke(entityId);
            }
        }
    }
}