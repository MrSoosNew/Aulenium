using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Buffers
{
    public class D3D11VertexBufferBinder(ID3D11DeviceContext context)
    {
        private ID3D11Buffer activeBuffer;

        public void Bind(D3D11Buffer vertexBuffer)
        {
            var rawBuffer = vertexBuffer.Buffer;
            if (rawBuffer != null && activeBuffer != rawBuffer)
            {
                activeBuffer = rawBuffer;
                context.IASetVertexBuffer(0, rawBuffer, (uint)D3D11VertexLayout.Stride, 0);
            }
        }

        public void Reset() => activeBuffer = null;
    }
}