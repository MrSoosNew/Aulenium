using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Environments;
using Core.Resources.Data.Materials;

namespace Engine.Render.Frame.CommandCollectors
{
    public class BackgroundGradientCollector : IFrameCommandCollector
    {
        private readonly string defaultMaterialKey;

        public BackgroundGradientCollector(string defaultMaterialKey = "background_gradient_material.json")
        {
            this.defaultMaterialKey = defaultMaterialKey;
        }

        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();

            foreach (var id in database.Query<Transform, BackgroundGradientRenderer, MaterialRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var gradientComp = database.GetComponent<BackgroundGradientRenderer>(id);
                var renderMat = database.GetComponent<MaterialRenderer>(id);

                string materialKey = renderMat.MaterialKey;

                if (!resourceService.TryGetResource<Material>(materialKey, out _))
                {
                    materialKey = defaultMaterialKey;
                    ref var newMaterial = ref database.GetComponent<MaterialRenderer>(id);
                    newMaterial.MaterialKey = materialKey;
                }

                var material = renderDataService.GetMaterial(materialKey);
                if (material == null || material?.ShaderProgram == null)
                    continue;

                var data = new BackgroundGradientData(
                    gradientComp.TopColor, 
                    gradientComp.BottomColor, 
                    trans.Position, 
                    gradientComp.Range, 
                    gradientComp.Smoothness, 
                    gradientComp.Offset);

                var command = new BackgroundGradientCommand(fullscreenBuffer, material, data);

                frameStorage.GetQueue<BackgroundGradientCommand>().Add(command);
            }
        }
    }
}