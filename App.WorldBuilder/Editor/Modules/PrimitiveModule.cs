using App.WorldEditor.Editor.Models;
using Core.ECS;
using Core.Math.Vectors;
using Core.Resource.Environments;
using Framework.Host.Plugins;

namespace App.WorldEditor.Editor.Modules
{
    public class PrimitiveModule(EditorContext context, Action<string, LogLevel>? logger) : ModuleBase(context, logger)
    {
        public EntityId? CreateCube() => 
            Create("куб", (p, w) => p.CreateCube(w, Vector3.Zero));
        public EntityId? CreateSphere() => 
            Create("сфера", (p, w) => p.CreateSphere(w, Vector3.Zero));
        public EntityId? CreatePlane() => 
            Create("плоскость", (p, w) => p.CreatePlane(w, Vector3.Zero));

        public EntityId? CreateGradientBackground() => 
            Create("градиентный фон", (p, w) => p.CreateGradientBackground(w, Vector3.Zero));
        public EntityId? CreatePanoramaBackground() => 
            Create("панорамный фон", (p, w) => p.CreatePanoramaBackground(w, Vector3.Zero));

        public EntityId? CreateDirectionalLight() => 
            Create("направленный свет", (p, w) => p.CreateDirectionalLight(w, Vector3.Zero, new Vector3(-1, -1, 0)));
        public EntityId? CreateSpotLight() => 
            Create("прожектор", (p, w) => p.CreateSpotLight(w, Vector3.Zero, new Vector3(0, -1, 0)));
        public EntityId? CreatePointLight() => 
            Create("точечный свет", (p, w) => p.CreatePointLight(w, Vector3.Zero));
        public EntityId? CreateAmbientLight() => 
            Create("рассеянный свет", (p, w) => p.CreateAmbientLight(w, Vector3.Zero));

        public EntityId? CreateCamera() => 
            Create("камера", (p, w) => p.CreateCamera(w, new Vector3(0, 5, -10)));
        public EntityId? CreateActiveCamera() => 
            Create("активная камера", (p, w) => p.CreateActiveCamera(w, new Vector3(0, 5, -10)));

        private EntityId? Create(string name, Func<PrimitivesPlugin, World, EntityId> factory)
        {
            var world = Context.ActiveWorld;
            if (world == null)
            {
                LogError($"Нет активного мира для создания: {name}");
                return null;
            }

            var primitives = Context.GetPlugin<PrimitivesPlugin>();
            var entity = factory(primitives, world);

            LogInfo($"Создан объект: {name} (Entity_{entity.Value})");
            return entity;
        }
    }
}