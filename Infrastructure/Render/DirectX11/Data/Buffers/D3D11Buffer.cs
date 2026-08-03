using Core.Render.Data.Buffers;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Buffers
{
    public class D3D11Buffer : IBuffer
    {
        public ID3D11Buffer Buffer { get; }
        public int Count { get; }

        public D3D11Buffer(ID3D11Buffer buffer, int count)
        {
            Buffer = buffer;
            Count = count;
        }

        public void Dispose()
        {
            Buffer?.Dispose();
        }
    }
}