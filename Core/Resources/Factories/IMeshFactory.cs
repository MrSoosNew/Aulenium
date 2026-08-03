using Core.Render.Data.Buffers;
using Core.Render.Data.Meshes;
using Core.Resources.Data.Geometries;

namespace Core.Resources.Factories
{
    public interface IMeshFactory
    {
        public IMesh CreateRenderMesh(IBuffer vertexBuffer, IBuffer indexBuffer);
        public MeshData ProcessMeshData(MeshData rawData);
    }
}