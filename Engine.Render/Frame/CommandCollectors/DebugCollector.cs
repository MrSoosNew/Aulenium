using Core.Content.ECS.Components;
using Core.ECS;
using Core.Render;
using Core.Render.Frame;
using Core.Resource;

namespace Engine.Render.Frame.CommandCollectors
{
    public class DebugCollector(string defaultShaderKey = "debug.shdr") : IFrameCommandCollector
    {
        public void Collect(
            IRender renderer,
            IEntityDatabase database,
            IRenderDataCache renderDataService,
            IResourceRegistry resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<DebugCommand>();

            foreach (var id in database.Query<Debug, ShaderRenderer>())
            {
                var debug = database.GetComponent<Debug>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string shaderKey = renderDataService.GetValidShaderKey(renderShader.ShaderKey, defaultShaderKey);
                var shader = renderDataService.GetShaderProgram(shaderKey);

                queue.Add(new DebugCommand(fullscreenBuffer, shader, debug.Mode));
            }
        }
    }
}