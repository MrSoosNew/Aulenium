using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Geometries;
using Core.Resources.Data.Materials;

namespace Engine.Render.Frame.CommandCollectors
{
    public class GeometryCollector : IFrameCommandCollector
    {
        private readonly string defaultMaterialKey;
        private readonly string defaultMeshKey;

        public GeometryCollector(
            string defaultMaterialKey = "mesh_medium_material.json",
            string defaultMeshKey = "cube.json")
        {
            this.defaultMaterialKey = defaultMaterialKey;
            this.defaultMeshKey = defaultMeshKey;
        }

        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            foreach (var id in database.Query<MeshRenderer, MaterialRenderer, WorldTransform>())
            {
                var trans = database.GetComponent<WorldTransform>(id);
                var renderMesh = database.GetComponent<MeshRenderer>(id);
                var renderMat = database.GetComponent<MaterialRenderer>(id);

                string meshKey = renderMesh.MeshKey;
                string materialKey = renderMat.MaterialKey;

                if (!resourceService.TryGetResource<Mesh>(meshKey, out _))
                {
                    meshKey = defaultMeshKey;
                    ref var newMesh = ref database.GetComponent<MeshRenderer>(id);
                    newMesh.MeshKey = meshKey;
                }

                if (!resourceService.TryGetResource<Material>(materialKey, out _))
                {
                    materialKey = defaultMaterialKey;
                    ref var newMaterial = ref database.GetComponent<MaterialRenderer>(id);
                    newMaterial.MaterialKey = materialKey;
                }

                var mesh = renderDataService.GetMesh(meshKey);
                var material = renderDataService.GetMaterial(materialKey);
                if (material == null || material?.ShaderProgram == null)
                    continue;

                var command = new GeometryCommand(mesh, material, trans.Matrix);

                frameStorage.GetQueue<GeometryCommand>().Add(command);
            }
        }
    }
}