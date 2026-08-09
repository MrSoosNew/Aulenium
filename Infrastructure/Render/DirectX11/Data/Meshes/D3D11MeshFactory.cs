using Core.Render.Data.Buffers;
using Core.Render.Data.Meshes;
using Core.Resources.Data.Geometries;

namespace Infrastructure.Render.DirectX11.Data.Meshes
{
    public class D3D11MeshFactory : IMeshFactory
    {
        public IMesh CreateRenderMesh(IBuffer vertexBuffer, IBuffer indexBuffer, RenderPrimitiveTopology primitiveTopology)
        {
            return new D3D11Mesh(vertexBuffer, indexBuffer, primitiveTopology);
        }
    }
}