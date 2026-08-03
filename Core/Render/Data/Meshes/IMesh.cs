using Core.Render.Data.Buffers;

namespace Core.Render.Data.Meshes
{
    public interface IMesh : IDisposable
    {
        IBuffer VertexBuffer { get; }
        IBuffer IndexBuffer { get; }
    }
}