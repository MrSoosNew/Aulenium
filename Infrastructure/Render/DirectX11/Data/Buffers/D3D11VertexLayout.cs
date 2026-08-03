using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Infrastructure.Render.DirectX11.Data.Buffers
{
    public static class D3D11VertexLayout
    {
        public static readonly InputElementDescription[] Elements = new InputElementDescription[]
        {
            new InputElementDescription("POSITION", 0, Format.R32G32B32_Float, 0, 0),    // 12 байт (смещение 0)
            new InputElementDescription("NORMAL", 0, Format.R32G32B32_Float, 12, 0),     // 12 байт (смещение 12)
            new InputElementDescription("TANGENT", 0, Format.R32G32B32_Float, 24, 0),    // 12 байт (смещение 24)
            new InputElementDescription("TEXCOORD", 0, Format.R32G32_Float, 36, 0),      // 8 байт  (смещение 36)
            new InputElementDescription("COLOR", 0, Format.R8G8B8A8_UNorm, 44, 0)        // 4 байта (смещение 44)
        };

        // 12 + 12 + 12 + 8 + 4
        public static readonly int Stride = 48;
    }
}