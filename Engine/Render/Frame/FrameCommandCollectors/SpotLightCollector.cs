using Core.ECS.Components.Types;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Lights;
using Core.Resources.Data.Materials;

namespace Engine.Render.Frame.FrameCommandCollectors
{
    public class SpotLightCollector : IFrameCommandCollector
    {
        private const string DefaultMaterialKey = "light_spot.json";

        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            var fullscreenBuffer = renderDataService.GetFullscreenTriangleBuffer();
            if (fullscreenBuffer == null)
                return;

            foreach (var (id, transform, light, renderMat) in database.Query<Transform, SpotLight, MaterialRenderer>())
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

                var lightData = new SpotLightData
                {
                    Position = transform.Position,
                    Direction = transform.Rotation.Forward.Normalized(),
                    Color = light.Color,
                    Intensity = light.Intensity,
                    Range = light.Range,
                    InnerAngle = light.InnerAngle,
                    OuterAngle = light.OuterAngle
                };

                frameStorage.SpotLightCommands.Add(new SpotLightCommand(fullscreenBuffer, material, lightData));
            }
        }
    }
}