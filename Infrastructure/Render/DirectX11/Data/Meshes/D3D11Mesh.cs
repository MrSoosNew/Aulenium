using Core.Render.Data.Buffers;
using Core.Render.Data.Meshes;
using Core.Resources.Data.Geometries;

namespace Infrastructure.Render.DirectX11.Data.Meshes
{
    public class D3D11Mesh : IMesh
    {
        public IBuffer VertexBuffer { get; }
        public IBuffer IndexBuffer { get; }
        public RenderPrimitiveTopology PrimitiveTopology { get; }

        public D3D11Mesh(IBuffer vertexBuffer, IBuffer indexBuffer, RenderPrimitiveTopology primitiveTopology)
        {
            VertexBuffer = vertexBuffer;
            IndexBuffer = indexBuffer;
            PrimitiveTopology = primitiveTopology;
        }

        public void Dispose()
        {
            VertexBuffer?.Dispose();
            IndexBuffer?.Dispose();
        }
    }
}