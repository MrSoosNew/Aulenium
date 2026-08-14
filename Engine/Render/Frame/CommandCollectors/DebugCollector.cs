using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Materials;

namespace Engine.Render.Frame.CommandCollectors
{
    public class DebugCollector : IFrameCommandCollector
    {
        private readonly string defaultMaterialKey;

        public DebugCollector(string defaultMaterialKey = "debug_material.json")
        {
            this.defaultMaterialKey = defaultMaterialKey;
        }

        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();

            foreach (var id in database.Query<Debug>())
            {
                var debug = database.GetComponent<Debug>(id);

                string materialKey = debug.MaterialKey;

                if (!resourceService.TryGetResource<Material>(materialKey, out _))
                {
                    materialKey = defaultMaterialKey;
                    ref var newDebug = ref database.GetComponent<Debug>(id);
                    newDebug.MaterialKey = materialKey;
                }

                var material = renderDataService.GetMaterial(materialKey);
                if (material == null || material?.ShaderProgram == null)
                    continue;

                float nearPlane = 0.1f;
                float farPlane = 100;

                foreach (var cameraId in database.Query<ActiveCamera, Camera, CameraState>())
                {
                    var camera = database.GetComponent<Camera>(cameraId);
                    nearPlane = camera.NearPlane;
                    farPlane = camera.FarPlane;
                }

                var command = new DebugCommand(fullscreenBuffer, material, nearPlane, farPlane, debug.Mode);

                frameStorage.GetQueue<DebugCommand>().Add(command);
            }
        }
    }
}