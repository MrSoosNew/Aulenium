using Math.Utilities;
using Math.Vectors;

namespace Math.Color
{
    public readonly record struct Color32
    {
        public readonly byte R;
        public readonly byte G;
        public readonly byte B;
        public readonly byte A;

        public Color32(byte r, byte g, byte b, byte a)
        {
            R = r; 
            G = g; 
            B = b; 
            A = a;
        }

        public byte[] ToArray()
        {
            return [R, G, B, A];
        }

        public ColorHDR ToColorHDR()
        {
            return new ColorHDR(R / 255f, G / 255f, B / 255f, A / 255f);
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

        public static Color32 White => new(255, 255, 255, 255);
        public static Color32 Black => new(0, 0, 0, 255);
        public static Color32 Red => new(255, 0, 0, 255);
        public static Color32 Green => new(0, 255, 0, 255);
        public static Color32 Blue => new(0, 0, 255, 255);

        public static Color32 FromColorHDR(ColorHDR color)
        {
            byte r, g, b, a;

            r = (byte)MathUtils.Clamp(color.R * 255f, 0f, 255f);
            g = (byte)MathUtils.Clamp(color.G * 255f, 0f, 255f);
            b = (byte)MathUtils.Clamp(color.B * 255f, 0f, 255f);
            a = (byte)MathUtils.Clamp(color.A * 255f, 0f, 255f);

            return new Color32(r, g, b, a);
        }
    }
}