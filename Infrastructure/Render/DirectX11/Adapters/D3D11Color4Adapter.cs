using Math.Color;
using Vortice.Mathematics;

namespace Infrastructure.Render.DirectX11.Adapters
{
    public static class D3D11Color4Adapter
    {
        public static Color4 FromColorHDR(ColorHDR color)
        {
            return new Color4(color.R, color.G, color.B, color.A);
        }

        public static Color4 FromColor32(Color32 color)
        {
            return new Color4(color.R, color.G, color.B, color.A);
        }
    }
}