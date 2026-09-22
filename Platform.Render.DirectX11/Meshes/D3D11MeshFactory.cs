using Core.Render.Buffers;
using Core.Render.Meshes;
using Core.Resource.Geometries;

namespace Platform.Render.DirectX11.Meshes
{
    public class D3D11MeshFactory : IMeshFactory
    {
        public IMesh CreateRenderMesh(IBuffer vertexBuffer, IBuffer indexBuffer, RenderPrimitiveTopology primitiveTopology)
        {
            return new D3D11Mesh(vertexBuffer, indexBuffer, primitiveTopology);
        }
    }
}