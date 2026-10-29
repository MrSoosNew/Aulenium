using Core.Content.ECS.Components;
using Core.ECS;
using Core.Render;
using Core.Render.Frame;
using Core.Resource;
using Core.Resource.Environments;

namespace Engine.Render.Frame.CommandCollectors
{
    public class BackgroundPanoramaCollector(string defaultMaterialKey = "background_panorama.mat", string defaultShaderKey = "background_panorama.shdr") : IFrameCommandCollector
    {
        public void Collect(
            IRender renderer,
            IEntityDatabase database,
            IRenderDataCache renderDataService,
            IResourceRegistry resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<BackgroundPanoramaCommand>();

            foreach (var id in database.Query<Transform, BackgroundPanoramaRenderer, MaterialRenderer, ShaderRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var panoramaComp = database.GetComponent<BackgroundPanoramaRenderer>(id);
                var renderMat = database.GetComponent<MaterialRenderer>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string materialKey = renderDataService.GetValidMaterialKey(renderMat.MaterialKey, defaultMaterialKey);
                var material = renderDataService.GetMaterial(materialKey);

                string shaderKey = renderDataService.GetValidShaderKey(renderShader.ShaderKey, defaultShaderKey);
                var shader = renderDataService.GetShaderProgram(shaderKey);

                var data = new BackgroundCubemapData(trans.Position, panoramaComp.Range);

                queue.Add(new BackgroundPanoramaCommand(fullscreenBuffer, material, shader, data));
            }
        }
    }
}