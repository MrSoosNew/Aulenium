using Core.ECS.Components.Types;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Lights;
using Core.Resources.Data.Materials;

namespace Engine.Render.Frame.FrameCommandCollectors
{
    public class PointLightCollector : IFrameCommandCollector
    {
        private const string DefaultMaterialKey = "light_point.json";

        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            if (fullscreenBuffer == null)
                return;

            foreach (var (id, transform, light, renderMat) in database.Query<Transform, PointLight, MaterialRenderer>())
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

                var lightData = new PointLightData
                {
                    Position = transform.Position,
                    Color = light.Color,
                    Intensity = light.Intensity,
                    Range = light.Range
                };

                frameStorage.PointLightCommands.Add(new PointLightCommand(fullscreenBuffer, material, lightData));
            }
        }
    }
}