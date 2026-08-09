using Core.Render.Data.Buffers;
using Core.Resources.Data.Geometries;

namespace Core.Render.Data.Meshes
{
    public interface IMesh : IDisposable
    {
        public IBuffer VertexBuffer { get; }
        public IBuffer IndexBuffer { get; }
        public RenderPrimitiveTopology PrimitiveTopology { get; }
    }
}