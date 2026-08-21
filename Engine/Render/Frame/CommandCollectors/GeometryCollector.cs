using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Geometries;
using Core.Resources.Data.Materials;
using Core.Resources.Data.Shaders;

namespace Engine.Render.Frame.CommandCollectors
{
    public class GeometryCollector(string defaultMaterialKey = "mesh_medium_material.json", string defaultShaderKey = "basic.json", string defaultMeshKey = "cube.json") : IFrameCommandCollector
    {
        public void Collect(
            IEntityDatabase database,
            IDataService renderDataService,
            IResourceService resourceService,
            FrameStorage frameStorage)
        {
            var queue = frameStorage.GetQueue<GeometryCommand>();

            foreach (var id in database.Query<MeshRenderer, MaterialRenderer, ShaderRenderer, WorldTransform>())
            {
                var trans = database.GetComponent<WorldTransform>(id);
                var renderMesh = database.GetComponent<MeshRenderer>(id);
                var renderMaterial = database.GetComponent<MaterialRenderer>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string meshKey = renderMesh.MeshKey;
                string materialKey = renderMaterial.MaterialKey;
                string shaderKey = renderShader.ShaderKey;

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

                if (!resourceService.TryGetResource<ShaderProgram>(shaderKey, out _))
                {
                    shaderKey = defaultShaderKey;
                    ref var newShader = ref database.GetComponent<ShaderRenderer>(id);
                    newShader.ShaderKey = shaderKey;
                }

                var mesh = renderDataService.GetMesh(meshKey);
                var material = renderDataService.GetMaterial(materialKey);
                var shader = renderDataService.GetShaderProgram(shaderKey);

                queue.Add(new GeometryCommand(mesh, material, shader, trans.Matrix));
            }
        }
    }
}