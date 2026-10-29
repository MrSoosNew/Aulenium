using Core.Content.ECS.Components;
using Core.ECS;
using Core.Render;
using Core.Render.Frame;
using Core.Resource;
using Core.Resource.Environments;

namespace Engine.Render.Frame.CommandCollectors
{
    public class BackgroundGradientCollector(string defaultShaderKey = "background_gradient.shdr") : IFrameCommandCollector
    {
        public void Collect(
            IRender renderer,
            IEntityDatabase database,
            IRenderDataCache renderDataService,
            IResourceRegistry resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<BackgroundGradientCommand>();

            foreach (var id in database.Query<Transform, BackgroundGradientRenderer, ShaderRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var gradientComp = database.GetComponent<BackgroundGradientRenderer>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string shaderKey = renderDataService.GetValidShaderKey(renderShader.ShaderKey, defaultShaderKey);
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