using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Environments;
using Core.Resources.Data.Shaders;

namespace Engine.Render.Frame.CommandCollectors
{
    public class BackgroundGradientCollector(string defaultShaderKey = "background_gradient.json") : IFrameCommandCollector
    {
        public void Collect(IEntityDatabase database, IDataService renderDataService, IResourceService resourceService, FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<BackgroundGradientCommand>();

            foreach (var id in database.Query<Transform, BackgroundGradientRenderer, ShaderRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var gradientComp = database.GetComponent<BackgroundGradientRenderer>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string shaderKey = renderShader.ShaderKey;

                if (!resourceService.TryGetResource<ShaderProgram>(shaderKey, out _))
                {
                    shaderKey = defaultShaderKey;
                    ref var newShader = ref database.GetComponent<ShaderRenderer>(id);
                    newShader.ShaderKey = shaderKey;
                }

                var shader = renderDataService.GetShaderProgram(shaderKey);

                var data = new BackgroundGradientData(
                    gradientComp.TopColor, gradientComp.BottomColor, 
                    trans.Position, gradientComp.Range, 
                    gradientComp.Smoothness, gradientComp.Offset);

                queue.Add(new BackgroundGradientCommand(fullscreenBuffer, shader, data));
            }
        }
    }
}