using Math.Utilities;
using Math.Vectors;

namespace Math.Color
{
    public readonly struct ColorHDR
    {
        public readonly float R;
        public readonly float G;
        public readonly float B;
        public readonly float A;

        public ColorHDR(float r, float g, float b, float a)
        {
            R = r; 
            G = g; 
            B = b; 
            A = a;
        }

        public Color32 ToColor32()
        {
            byte r, g, b, a;

            r = (byte)MathUtils.Clamp(R * 255f, 0f, 255f);
            g = (byte)MathUtils.Clamp(G * 255f, 0f, 255f);
            b = (byte)MathUtils.Clamp(B * 255f, 0f, 255f);
            a = (byte)MathUtils.Clamp(A * 255f, 0f, 255f);

            return new Color32(r, g, b, a);
        }

        public Vector3 ToVector3()
        {
            return new Vector3(R, G, B);
        }

        public Vector4 ToVector4()
        {
            return new Vector4(R, G, B, A);
        }

        public override string ToString()
        {
            return $"R: {R}, G: {G}, B: {B}, A: {A}";
        }

        public static ColorHDR White => new ColorHDR(1f, 1f, 1f, 1f);
        public static ColorHDR Black => new ColorHDR(0, 0, 0, 1f);
        public static ColorHDR Red => new ColorHDR(1f, 0, 0, 1f);
        public static ColorHDR Green => new ColorHDR(0, 1f, 0, 1f);
        public static ColorHDR Blue => new ColorHDR(0, 0, 1f, 1f);
        public static ColorHDR Yellow => new ColorHDR(1f, 1f, 0f, 1f);
        public static ColorHDR Purple => new ColorHDR(1f, 0f, 1f, 1f);
        public static ColorHDR Cyan => new ColorHDR(0f, 1f, 1f, 1f);

        public static ColorHDR FromColor32(Color32 color)
        {
            return new ColorHDR(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f);
        }
    }
}