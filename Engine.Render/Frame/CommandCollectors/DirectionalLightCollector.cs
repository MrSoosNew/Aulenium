using Core.Content.ECS.Components;
using Core.ECS;
using Core.Render;
using Core.Render.Frame;
using Core.Resource;
using Core.Resource.Lights;

namespace Engine.Render.Frame.CommandCollectors
{
    public class DirectionalLightCollector(string defaultShaderKey = "light_directional.shdr") : IFrameCommandCollector
    {
        public void Collect(
            IRender renderer,
            IEntityDatabase database,
            IRenderDataCache renderDataService,
            IResourceRegistry resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<DirectionalLightCommand>();

            foreach (var id in database.Query<Transform, DirectionalLight, ShaderRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var light = database.GetComponent<DirectionalLight>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string shaderKey = renderDataService.GetValidShaderKey(renderShader.ShaderKey, defaultShaderKey);
                var shader = renderDataService.GetShaderProgram(shaderKey);

                var lightData = new DirectionalLightData(
                    trans.Position, trans.Rotation.Forward.Normalized(), 
                    light.Color, light.Intensity, light.Range);

                queue.Add(new DirectionalLightCommand(fullscreenBuffer, shader, lightData));
            }
        }
    }
}