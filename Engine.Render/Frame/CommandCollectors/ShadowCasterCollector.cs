using Core.Content.ECS.Components;
using Core.ECS;
using Core.Render;
using Core.Render.Frame;
using Core.Resource;

namespace Engine.Render.Frame.CommandCollectors
{
    public class ShadowCasterCollector(string defaultMeshKey = "cube.mesh", string defaultShaderKey = "shadow.shdr") : IFrameCommandCollector
    {
        public void Collect(
            IRender renderer,
            IEntityDatabase database,
            IRenderDataCache renderDataService,
            IResourceRegistry resourceService,
            FrameStorage frameStorage)
        {
            var shader = renderDataService.GetShaderProgram(defaultShaderKey);
            var queue = frameStorage.GetQueue<ShadowCasterCommand>();

            foreach (var id in database.Query<ShadowCaster, MeshRenderer, WorldTransform>())
            {
                var trans = database.GetComponent<WorldTransform>(id);
                var renderMesh = database.GetComponent<MeshRenderer>(id);

                string meshKey = renderDataService.GetValidMeshKey(renderMesh.MeshKey, defaultMeshKey);
                var mesh = renderDataService.GetMesh(meshKey);

                queue.Add(new ShadowCasterCommand(mesh, shader, trans.Matrix));
            }
        }
    }
}