using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Environments;
using Core.Resources.Data.Materials;

namespace Engine.Render.Frame.CommandCollectors
{
    public class BackgroundPanoramaCollector : IFrameCommandCollector
    {
        private const string DefaultMaterialKey = "background_panorama_material.json";

        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();

            foreach (var id in database.Query<Transform, BackgroundPanoramaRenderer, MaterialRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var panoramaComp = database.GetComponent<BackgroundPanoramaRenderer>(id);
                var renderMat = database.GetComponent<MaterialRenderer>(id);

                string materialKey = renderMat.MaterialKey;

                if (!resourceService.TryGetResource<Material>(materialKey, out _))
                {
                    materialKey = DefaultMaterialKey;
                    ref var newMaterial = ref database.GetComponent<MaterialRenderer>(id);
                    newMaterial.MaterialKey = materialKey;
                }

                var material = renderDataService.GetMaterial(materialKey);
                if (material == null || material?.ShaderProgram == null)
                    continue;

                var data = new BackgroundCubemapData(
                    trans.Position, 
                    panoramaComp.Range);

                var command = new BackgroundPanoramaCommand(fullscreenBuffer, material, data);

                frameStorage.GetQueue<BackgroundPanoramaCommand>().Add(command);
            }
        }
    }
}