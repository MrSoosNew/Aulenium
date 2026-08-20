using Content.ECS.Components;
using Core.ECS.Entities;
using Core.Render.Data;
using Core.Render.Frame;
using Core.Resources;
using Core.Resources.Data.Geometries;

namespace Engine.Render.Frame.CommandCollectors
{
    public class ShadowCasterCollector : IFrameCommandCollector
    {
        private readonly string defaultMeshKey;

        public ShadowCasterCollector(string defaultMeshKey = "cube.json")
        {
            this.defaultMeshKey = defaultMeshKey;
        }

        public void Collect(
            IEntityDatabase database, 
            IDataService renderDataService, 
            IResourceService resourceService, 
            FrameStorage frameStorage)
        {
            var queue = frameStorage.GetQueue<ShadowCasterCommand>();

            foreach (var id in database.Query<ShadowCaster, MeshRenderer, WorldTransform>())
            {
                var trans = database.GetComponent<WorldTransform>(id);
                var renderMesh = database.GetComponent<MeshRenderer>(id);

                string meshKey = renderMesh.MeshKey;

                if (!resourceService.TryGetResource<Mesh>(meshKey, out _))
                {
                    meshKey = defaultMeshKey;
                    ref var newMesh = ref database.GetComponent<MeshRenderer>(id);
                    newMesh.MeshKey = meshKey;
                }

                var mesh = renderDataService.GetMesh(meshKey);

                queue.Add(new ShadowCasterCommand(mesh, trans.Matrix));
            }
        }
    }
}