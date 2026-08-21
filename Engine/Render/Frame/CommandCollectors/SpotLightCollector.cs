using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Lights;
using Core.Resources.Data.Shaders;

namespace Engine.Render.Frame.CommandCollectors
{
    public class SpotLightCollector(string defaultShaderKey = "light_spot.json") : IFrameCommandCollector
    {
        public void Collect(IEntityDatabase database, IDataService renderDataService, IResourceService resourceService, FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<SpotLightCommand>();

            foreach (var id in database.Query<Transform, SpotLight, ShaderRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var light = database.GetComponent<SpotLight>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string shaderKey = renderShader.ShaderKey;

                if (!resourceService.TryGetResource<ShaderProgram>(shaderKey, out _))
                {
                    shaderKey = defaultShaderKey;
                    ref var newShader = ref database.GetComponent<ShaderRenderer>(id);
                    newShader.ShaderKey = shaderKey;
                }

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