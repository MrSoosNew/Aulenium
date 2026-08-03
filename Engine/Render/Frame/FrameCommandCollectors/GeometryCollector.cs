using Core.ECS.Components.Types;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Geometries;
using Core.Resources.Data.Materials;

namespace Engine.Render.Frame.FrameCommandCollectors
{
    public class GeometryCollector : IFrameCommandCollector
    {
        private const string DefaultMaterialKey = "mesh_medium_material.json";
        private const string DefaultMeshKey = "cube.obj";

        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            foreach (var (id, renderMesh, renderMat, transform) in database.Query<MeshRenderer, MaterialRenderer, WorldTransform>())
            {
                string meshKey = renderMesh.MeshKey;
                string materialKey = renderMat.MaterialKey;

                if (!resourceService.TryGetResource<Mesh>(meshKey, out _))
                {
                    meshKey = DefaultMeshKey;
                    ref var newMesh = ref database.GetComponent<MeshRenderer>(id);
                    newMesh.MeshKey = meshKey;
                }

                if (!resourceService.TryGetResource<Material>(materialKey, out _))
                {
                    materialKey = DefaultMaterialKey;
                    ref var newMaterial = ref database.GetComponent<MaterialRenderer>(id);
                    newMaterial.MaterialKey = materialKey;
                }

                var mesh = renderDataService.GetRenderMesh(meshKey);
                var material = renderDataService.GetMaterial(materialKey);

                frameStorage.GeometryCommands.Add(new GeometryCommand(mesh.VertexBuffer, mesh.IndexBuffer, material, transform.Matrix));
            }
        }
    }
}