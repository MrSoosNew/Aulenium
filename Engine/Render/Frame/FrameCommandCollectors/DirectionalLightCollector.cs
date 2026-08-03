using Core.ECS.Components.Types;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Lights;
using Core.Resources.Data.Materials;

namespace Engine.Render.Frame.FrameCommandCollectors
{
    public class DirectionalLightCollector : IFrameCommandCollector
    {
        private const string DefaultMaterialKey = "light_directional.json";

        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            if (fullscreenBuffer == null)
                return;

            foreach (var (id, transform, light, renderMat) in database.Query<Transform, DirectionalLight, MaterialRenderer>())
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

                var lightData = new DirectionalLightData
                {
                    Direction = transform.Rotation.Forward.Normalized(),
                    Color = light.Color,
                    Intensity = light.Intensity,
                    Range = light.Range
                };

                frameStorage.DirectionalLightCommands.Add(new DirectionalLightCommand(fullscreenBuffer, material, lightData));
            }
        }
    }
}