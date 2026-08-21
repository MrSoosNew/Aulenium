using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Lights;
using Core.Resources.Data.Shaders;

namespace Engine.Render.Frame.CommandCollectors
{
    public class PointLightCollector(string defaultShaderKey = "light_point.json") : IFrameCommandCollector
    {
        public void Collect(IEntityDatabase database, IDataService renderDataService, IResourceService resourceService, FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<PointLightCommand>();

            foreach (var id in database.Query<Transform, PointLight, ShaderRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var light = database.GetComponent<PointLight>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string shaderKey = renderShader.ShaderKey;

                if (!resourceService.TryGetResource<ShaderProgram>(shaderKey, out _))
                {
                    shaderKey = defaultShaderKey;
                    ref var newShader = ref database.GetComponent<ShaderRenderer>(id);
                    newShader.ShaderKey = shaderKey;
                }

                var shader = renderDataService.GetShaderProgram(shaderKey);

                var lightData = new PointLightData(
                    trans.Position, light.Color, 
                    light.Intensity, light.Range);

                queue.Add(new PointLightCommand(fullscreenBuffer, shader, lightData));
            }
        }
    }
}