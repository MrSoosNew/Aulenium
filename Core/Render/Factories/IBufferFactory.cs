using Core.Render.Data.Buffers;
using Core.Resources.Data.Geometries;

namespace Core.Render.Factories
{
    public interface IBufferFactory
    {
        public IBuffer CreateVertexBuffer(Vertex[] vertices);
        public IBuffer CreateIndexBuffer(int[] indices);
        public IBuffer CreateConstantBuffer(int sizeInBytes);
        public IBuffer CreateFullscreenTriangleBuffer();
        public IBuffer Update(IBuffer buffer, byte[] data);
    }
}