using Core.ECS;
using Core.Host;
using Core.Resource.Environments;
using Framework.Host.Plugins;

namespace App.WorldEditor.Editor
{
    public class EditorContext
    {
        public IEngineHost Engine { get; }

        public string? CurrentWorldKey { get; set; }
        public Dictionary<string, EntityId> EditorCameras { get; } = new();

        public World? ActiveWorld => Engine.GetPlugin<WorldPlugin>().ActiveWorld;

        public EditorContext(IEngineHost engine)
        {
            Engine = engine ?? throw new ArgumentNullException(nameof(engine));
        }

        public T GetPlugin<T>() where T : class, IEnginePlugin
        {
            return Engine.GetPlugin<T>();
        }

        public T GetService<T>(string key) where T : class
        {
            return Engine.Configurator.Get<T>(key);
        }

        public T GetService<T>(ConfiguratorKey<T> key) where T : class
        {
            return Engine.Configurator.Get<T>(key);
        }
    }
}