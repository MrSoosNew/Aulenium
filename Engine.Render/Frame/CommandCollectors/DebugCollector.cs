using Core.Content.ECS.Components;
using Core.ECS.Components;
using Core.ECS.Entities;
using Core.Render;
using Core.Render.Frame;
using Core.Resource;
using Core.Resource.Shaders;

namespace Engine.Render.Frame.CommandCollectors
{
    public class DebugCollector(string defaultShaderKey = "debug.shdr") : IFrameCommandCollector
    {
        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<DebugCommand>();

            foreach (var id in database.Query<Debug, ShaderRenderer>())
            {
                var debug = database.GetComponent<Debug>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string shaderKey = renderShader.ShaderKey;

                if (!resourceService.TryGetResource<ShaderProgram>(shaderKey, out _))
                {
                    shaderKey = defaultShaderKey;
                    ref var newShader = ref database.GetComponent<ShaderRenderer>(id);
                    newShader.ShaderKey = shaderKey;
                }

                var shader = renderDataService.GetShaderProgram(shaderKey);

                float nearPlane = 0.1f;
                float farPlane = 100;

                foreach (var cameraId in database.Query<ActiveCamera, Camera, CameraState>())
                {
                    var camera = database.GetComponent<Camera>(cameraId);
                    nearPlane = camera.NearPlane;
                    farPlane = camera.FarPlane;
                }

                queue.Add(new DebugCommand(fullscreenBuffer, shader, nearPlane, farPlane, debug.Mode));
            }
        }
    }
}