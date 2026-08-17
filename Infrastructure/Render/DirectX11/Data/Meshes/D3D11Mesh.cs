using Core.Render.Data.Buffers;
using Core.Render.Data.Meshes;
using Core.Resources.Data.Geometries;

namespace Infrastructure.Render.DirectX11.Data.Meshes
{
    public class D3D11Mesh(IBuffer vertexBuffer, IBuffer indexBuffer, RenderPrimitiveTopology primitiveTopology) : IMesh
    {
        public IBuffer VertexBuffer { get; } = vertexBuffer;
        public IBuffer IndexBuffer { get; } = indexBuffer;
        public RenderPrimitiveTopology PrimitiveTopology { get; } = primitiveTopology;

        public void Dispose()
        {
            VertexBuffer?.Dispose();
            IndexBuffer?.Dispose();
        }
    }
}