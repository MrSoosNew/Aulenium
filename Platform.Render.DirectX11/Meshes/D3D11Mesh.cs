using Core.Render.Buffers;
using Core.Render.Meshes;
using Core.Resource.Geometries;

namespace Platform.Render.DirectX11.Meshes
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