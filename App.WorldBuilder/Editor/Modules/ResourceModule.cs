using App.WorldEditor.Editor.Models;
using Framework.Host;
using Framework.Host.Plugins;

namespace App.WorldEditor.Editor.Modules
{
    public class ResourceModule(EditorContext context, Action<string, LogLevel>? logger) : ModuleBase(context, logger)
    {
        public void RefreshResources()
        {
            var resourcePlugin = Context.GetPlugin<ResourcePlugin>();
            resourcePlugin.LoadAllResources();

            LogInfo("Список ресурсов обновлён");
        }

        public List<ResourceModel> GetResources()
        {
            var resourceService = Context.GetService(ConfiguratorKeys.ResourceRegistry);
            var allResources = resourceService.GetAllResources();
            var resourceInfos = new List<ResourceModel>();

            foreach (var resource in allResources)
            {
                var resourceModel = new ResourceModel(
                    resource.Key,
                    resource.GetType().Name,
                    resource.FullPath);
                resourceInfos.Add(resourceModel);
            }

            return resourceInfos;
        }
    }
}