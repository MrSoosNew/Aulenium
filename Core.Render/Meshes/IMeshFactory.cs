using Core.Render.Buffers;
using Core.Resource.Geometries;

namespace Core.Render.Meshes
{
    public interface IMeshFactory
    {
        public IMesh CreateRenderMesh(IBuffer vertexBuffer, IBuffer indexBuffer, RenderPrimitiveTopology primitiveTopology);
    }
}