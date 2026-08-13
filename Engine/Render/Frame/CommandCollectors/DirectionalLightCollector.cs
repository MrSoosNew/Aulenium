using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Lights;
using Core.Resources.Data.Materials;

namespace Engine.Render.Frame.CommandCollectors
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

            foreach (var id in database.Query<Transform, DirectionalLight, MaterialRenderer>())
            {
                var trans = database.GetComponent<Transform>(id);
                var light = database.GetComponent<DirectionalLight>(id);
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

                var lightData = new DirectionalLightData(
                    trans.Position, 
                    trans.Rotation.Forward.Normalized(), 
                    light.Color, 
                    light.Intensity, 
                    light.Range);

                var command = new DirectionalLightCommand(fullscreenBuffer, material, lightData);

                frameStorage.GetQueue<DirectionalLightCommand>().Add(command);
            }
        }
    }
}