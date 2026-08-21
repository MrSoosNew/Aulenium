using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Environments;
using Core.Resources.Data.Materials;
using Core.Resources.Data.Shaders;

namespace Engine.Render.Frame.CommandCollectors
{
    public class BackgroundPanoramaCollector(string defaultMaterialKey = "background_panorama_material.json", string defaultShaderKey = "background_panorama.json") : IFrameCommandCollector
    {
        public void Collect(IEntityDatabase database, IDataService renderDataService, IResourceService resourceService, FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            var queue = frameStorage.GetQueue<BackgroundPanoramaCommand>();

            foreach (var id in database.Query<Transform, BackgroundPanoramaRenderer, MaterialRenderer, ShaderRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var panoramaComp = database.GetComponent<BackgroundPanoramaRenderer>(id);
                var renderMat = database.GetComponent<MaterialRenderer>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string materialKey = renderMat.MaterialKey;
                string shaderKey = renderShader.ShaderKey;

                if (!resourceService.TryGetResource<Material>(materialKey, out _))
                {
                    materialKey = defaultMaterialKey;
                    ref var newMaterial = ref database.GetComponent<MaterialRenderer>(id);
                    newMaterial.MaterialKey = materialKey;
                }

                if (!resourceService.TryGetResource<ShaderProgram>(shaderKey, out _))
                {
                    shaderKey = defaultShaderKey;
                    ref var newShader = ref database.GetComponent<ShaderRenderer>(id);
                    newShader.ShaderKey = shaderKey;
                }

                var material = renderDataService.GetMaterial(materialKey);
                var shader = renderDataService.GetShaderProgram(shaderKey);

                var data = new BackgroundCubemapData(trans.Position, panoramaComp.Range);

                queue.Add(new BackgroundPanoramaCommand(fullscreenBuffer, material, shader, data));
            }
        }
    }
}