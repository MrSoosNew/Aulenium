using Core.Content.ECS.Components;
using Core.ECS;
using Core.Render;
using Core.Render.Frame;
using Core.Resource;
using Core.Resource.Lights;

namespace Engine.Render.Frame.CommandCollectors
{
    public class PointLightCollector(string defaultShaderKey = "light_point.shdr") : IFrameCommandCollector
    {
        public void Collect(
            IRender renderer,
            IEntityDatabase database,
            IRenderDataCache renderDataService,
            IResourceRegistry resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<PointLightCommand>();

            foreach (var id in database.Query<Transform, PointLight, ShaderRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var light = database.GetComponent<PointLight>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string shaderKey = renderDataService.GetValidShaderKey(renderShader.ShaderKey, defaultShaderKey);
                var shader = renderDataService.GetShaderProgram(shaderKey);

                var lightData = new PointLightData(
                    trans.Position, light.Color, 
                    light.Intensity, light.Range);

                queue.Add(new PointLightCommand(fullscreenBuffer, shader, lightData));
            }
        }
    }
}