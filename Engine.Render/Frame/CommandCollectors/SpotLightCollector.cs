using Core.Content.ECS.Components;
using Core.ECS;
using Core.Render;
using Core.Render.Frame;
using Core.Resource;
using Core.Resource.Lights;

namespace Engine.Render.Frame.CommandCollectors
{
    public class SpotLightCollector(string defaultShaderKey = "light_spot.shdr") : IFrameCommandCollector
    {
        public void Collect(
            IRender renderer,
            IEntityDatabase database,
            IRenderDataCache renderDataService,
            IResourceRegistry resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<SpotLightCommand>();

            foreach (var id in database.Query<Transform, SpotLight, ShaderRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var light = database.GetComponent<SpotLight>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string shaderKey = renderDataService.GetValidShaderKey(renderShader.ShaderKey, defaultShaderKey);
                var shader = renderDataService.GetShaderProgram(shaderKey);

                var lightData = new SpotLightData(
                    trans.Position, trans.Rotation.Forward.Normalized(), 
                    light.Color, light.Intensity, light.Range, 
                    light.InnerAngle, light.OuterAngle);

                queue.Add(new SpotLightCommand(fullscreenBuffer, shader, lightData));
            }
        }
    }
}