using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Materials;

namespace Engine.Render.Frame.FrameCommandCollectors
{
    public class DebugCollector : IFrameCommandCollector
    {
        private const string DefaultMaterialKey = "debug_material.json";

        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            if (fullscreenBuffer == null) return;

            foreach (var id in database.Query<Debug>())
            {
                var debug = database.GetComponent<Debug>(id);

                string materialKey = debug.MaterialKey;

                if (!resourceService.TryGetResource<Material>(materialKey, out _))
                {
                    materialKey = DefaultMaterialKey;
                    ref var newDebug = ref database.GetComponent<Debug>(id);
                    newDebug.MaterialKey = materialKey;
                }

                var renderMaterial = renderDataService.GetMaterial(materialKey);

                float nearPlane = 0.1f;
                float farPlane = 100;

                foreach (var cameraId in database.Query<ActiveCamera, Camera, CameraState>())
                {
                    var camera = database.GetComponent<Camera>(cameraId);
                    nearPlane = camera.NearPlane;
                    farPlane = camera.FarPlane;
                }

                frameStorage.DebugCommands.Add(new DebugCommand(fullscreenBuffer, renderMaterial, nearPlane, farPlane, debug.Mode));
            }
        }
    }
}