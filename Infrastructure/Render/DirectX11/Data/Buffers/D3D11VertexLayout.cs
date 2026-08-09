using Core.Resources.Data.Geometries;
using System.Runtime.CompilerServices;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Infrastructure.Render.DirectX11.Data.Buffers
{
    public static class D3D11VertexLayout
    {
        public static readonly InputElementDescription[] Elements =
        [
            new("POSITION", 0, Format.R32G32B32_Float, 0, 0),    // 12 байт (смещение 0)
            new("NORMAL", 0, Format.R32G32B32_Float, 12, 0),     // 12 байт (смещение 12)
            new("TANGENT", 0, Format.R32G32B32_Float, 24, 0),    // 12 байт (смещение 24)
            new("TEXCOORD", 0, Format.R32G32_Float, 36, 0),      // 8 байт  (смещение 36)
            new("COLOR", 0, Format.R8G8B8A8_UNorm, 44, 0)        // 4 байта (смещение 44)
        ];

        public static readonly int Stride = Unsafe.SizeOf<Vertex>();
    }
}