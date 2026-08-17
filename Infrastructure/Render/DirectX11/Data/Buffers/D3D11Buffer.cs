using Core.Render.Data.Buffers;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Buffers
{
    public class D3D11Buffer(ID3D11Buffer buffer, int count) : IBuffer
    {
        public ID3D11Buffer Buffer { get; } = buffer;
        public int Count { get; } = count;

        public void Dispose()
        {
            Buffer?.Dispose();
        }
    }
}