using Core.Render.Buffers;
using Core.Resource.Geometries;

namespace Core.Render.Meshes
{
    public interface IMesh : IDisposable
    {
        public IBuffer VertexBuffer { get; }
        public IBuffer IndexBuffer { get; }
        public RenderPrimitiveTopology PrimitiveTopology { get; }
    }
}