using Core.Render.Data.Buffers;
using Core.Render.Data.Meshes;

namespace Infrastructure.Render.DirectX11.Data.Meshes
{
    public class D3D11Mesh : IMesh
    {
        public IBuffer VertexBuffer { get; }
        public IBuffer IndexBuffer { get; }

        public D3D11Mesh(IBuffer vertexBuffer, IBuffer indexBuffer)
        {
            VertexBuffer = vertexBuffer;
            IndexBuffer = indexBuffer;
        }

        public void Dispose()
        {
            VertexBuffer?.Dispose();
            IndexBuffer?.Dispose();
        }
    }
}