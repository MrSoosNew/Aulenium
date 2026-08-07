using Core.Render.Data.Buffers;
using Core.Resources.Data.Geometries;

namespace Core.Render.Data.Meshes
{
    public interface IMeshFactory
    {
        public IMesh CreateRenderMesh(IBuffer vertexBuffer, IBuffer indexBuffer);
        public MeshData ProcessMeshData(MeshData rawData);
    }
}