using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Lights;
using Core.Resources.Data.Shaders;

namespace Engine.Render.Frame.CommandCollectors
{
    public class DirectionalLightCollector(string defaultShaderKey = "light_directional.json") : IFrameCommandCollector
    {
        public void Collect(IEntityDatabase database, IDataService renderDataService, IResourceService resourceService, FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<DirectionalLightCommand>();

            foreach (var id in database.Query<Transform, DirectionalLight, ShaderRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var light = database.GetComponent<DirectionalLight>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string shaderKey = renderShader.ShaderKey;

                if (!resourceService.TryGetResource<ShaderProgram>(shaderKey, out _))
                {
                    shaderKey = defaultShaderKey;
                    ref var newShader = ref database.GetComponent<ShaderRenderer>(id);
                    newShader.ShaderKey = shaderKey;
                }

                var shader = renderDataService.GetShaderProgram(shaderKey);

                var lightData = new DirectionalLightData(
                    trans.Position, trans.Rotation.Forward.Normalized(), 
                    light.Color, light.Intensity, light.Range);

                queue.Add(new DirectionalLightCommand(fullscreenBuffer, shader, lightData));
            }
        }
    }
}