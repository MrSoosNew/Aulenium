using Core.ECS.Components.Types;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Environments;
using Core.Resources.Data.Materials;

namespace Engine.Render.Frame.FrameCommandCollectors
{
    public class BackgroundGradientCollector : IFrameCommandCollector
    {
        private const string DefaultMaterialKey = "background_gradient_material.json";

        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            if (fullscreenBuffer == null)
                return;

            foreach (var (id, transform, gradientComp, renderMat) in database.Query<Transform, BackgroundGradientRenderer, MaterialRenderer>())
            {
                string materialKey = renderMat.MaterialKey;

                if (!resourceService.TryGetResource<Material>(materialKey, out _))
                {
                    materialKey = DefaultMaterialKey;
                    ref var newMaterial = ref database.GetComponent<MaterialRenderer>(id);
                    newMaterial.MaterialKey = materialKey;
                }

                var material = renderDataService.GetMaterial(materialKey);
                if (material == null)
                    continue;

                var data = new BackgroundGradientData
                {
                    TopColor = gradientComp.TopColor,
                    BottomColor = gradientComp.BottomColor,
                    Position = transform.Position,
                    Range = gradientComp.Range,
                    Smoothness = gradientComp.Smoothness,
                    Offset = gradientComp.Offset
                };

                frameStorage.BackgroundGradientCommands.Add(new BackgroundGradientCommand(fullscreenBuffer, material, data));
            }
        }
    }
}