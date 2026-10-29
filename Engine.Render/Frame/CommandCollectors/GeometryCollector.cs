using Core.Content.ECS.Components;
using Core.ECS;
using Core.Render;
using Core.Render.Frame;
using Core.Resource;

namespace Engine.Render.Frame.CommandCollectors
{
    public class GeometryCollector(string defaultMaterialKey = "mesh_medium.mat", string defaultShaderKey = "basic.shdr", string defaultMeshKey = "cube.mesh") : IFrameCommandCollector
    {
        public void Collect(
            IRender renderer,
            IEntityDatabase database,
            IRenderDataCache renderDataService,
            IResourceRegistry resourceService,
            FrameStorage frameStorage)
        {
            var queue = frameStorage.GetQueue<GeometryCommand>();

            foreach (var id in database.Query<MeshRenderer, MaterialRenderer, ShaderRenderer, WorldTransform>())
            {
                var trans = database.GetComponent<WorldTransform>(id);
                var renderMesh = database.GetComponent<MeshRenderer>(id);
                var renderMat = database.GetComponent<MaterialRenderer>(id);
                var renderShader = database.GetComponent<ShaderRenderer>(id);

                string meshKey = renderDataService.GetValidMeshKey(renderMesh.MeshKey, defaultMeshKey);
                var mesh = renderDataService.GetMesh(meshKey);

                string materialKey = renderDataService.GetValidMaterialKey(renderMat.MaterialKey, defaultMaterialKey);
                var material = renderDataService.GetMaterial(materialKey);

                string shaderKey = renderDataService.GetValidShaderKey(renderShader.ShaderKey, defaultShaderKey);
                var shader = renderDataService.GetShaderProgram(shaderKey);

                queue.Add(new GeometryCommand(mesh, material, shader, trans.Matrix));
            }
        }
    }
}