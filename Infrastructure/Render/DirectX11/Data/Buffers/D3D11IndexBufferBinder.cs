using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Infrastructure.Render.DirectX11.Data.Buffers
{
    public class D3D11IndexBufferBinder(ID3D11DeviceContext context)
    {
        private const Format indexFormat = Format.R32_UInt;
        private ID3D11Buffer activeBuffer;

        public void Bind(D3D11Buffer indexBuffer)
        {
            var rawBuffer = indexBuffer.Buffer;
            if (rawBuffer != null && activeBuffer != rawBuffer)
            {
                activeBuffer = rawBuffer;
                context.IASetIndexBuffer(rawBuffer, indexFormat, 0);
            }
        }

        public void Reset() => activeBuffer = null;
    }
}