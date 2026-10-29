using App.WorldEditor.Editor.Controllers;
using App.WorldEditor.Editor.Modules;

namespace App.WorldEditor.Editor.Binders
{
    public class EntityBinder : IControlBinder
    {
        private readonly EntityModule entityModule;
        private readonly HierarchyController hierarchyController;
        private readonly ComponentBinder componentBinder;

        public EntityBinder(
            EntityModule entityModule,
            HierarchyController hierarchyController,
            ComponentBinder componentBinder)
        {
            this.entityModule = entityModule ?? throw new ArgumentNullException(nameof(entityModule));
            this.hierarchyController = hierarchyController ?? throw new ArgumentNullException(nameof(hierarchyController));
            this.componentBinder = componentBinder ?? throw new ArgumentNullException(nameof(componentBinder));
        }

        public void BindAll()
        {
            hierarchyController.SelectionChanged += OnEntitySelectionChanged;
            hierarchyController.CreateRequested += OnCreateEntity;
            hierarchyController.DeleteRequested += OnDeleteEntity;
            hierarchyController.CopyRequested += OnCopyEntity;
            hierarchyController.PasteRequested += OnPasteEntity;
        }

        public void UpdateHierarchy()
        {
            var entities = entityModule.GetHierarchy();
            hierarchyController.SetItems(entities);
        }

        public void SetTitle(string title)
        {
            hierarchyController.SetTitle(title);
        }

        public void SetEnabled(bool enabled)
        {
            hierarchyController.SetEnabled(enabled);
        }

        public void Clear()
        {
            hierarchyController.Clear();
            componentBinder.Clear();
        }

        private void OnEntitySelectionChanged(List<int> ids)
        {
            if (ids.Count == 1)
                componentBinder.ShowEntity(ids[0]);
            else
                componentBinder.Clear();
        }

        public void OnCreateEntity()
        {
            if (entityModule.CreateEntity().HasValue)
                UpdateHierarchy();
        }

        public void OnDeleteEntity()
        {
            var selected = hierarchyController.GetSelectedIds();
            if (entityModule.DeleteEntities(selected))
            {
                componentBinder.Clear();
                UpdateHierarchy();
            }
        }

        public void OnCopyEntity()
        {
            var selected = hierarchyController.GetSelectedIds();
            entityModule.CopyEntities(selected);
        }

        public void OnPasteEntity()
        {
            if (entityModule.PasteEntities())
                UpdateHierarchy();
        }
    }
}