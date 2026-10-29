using Core.Math.Utilities;
using Core.Math.Vectors;
using System.Globalization;

namespace Core.Math.Color
{
    public readonly record struct Color32 : IParsable<Color32>, IFormattable
    {
        public readonly byte R;
        public readonly byte G;
        public readonly byte B;
        public readonly byte A;

        public Color32(byte r, byte g, byte b, byte a)
        {
            R = r; G = g; B = b; A = a;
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

        public static Color32 White => new(255, 255, 255, 255);
        public static Color32 Black => new(0, 0, 0, 255);
        public static Color32 Red => new(255, 0, 0, 255);
        public static Color32 Green => new(0, 255, 0, 255);
        public static Color32 Blue => new(0, 0, 255, 255);

        public static Color32 FromColorHDR(ColorHDR color)
        {
            float r = color.R * 255;
            float g = color.G * 255;
            float b = color.B * 255;
            float a = color.A * 255;

            r = MathUtils.Clamp(r, 0, 255);
            g = MathUtils.Clamp(g, 0, 255);
            b = MathUtils.Clamp(b, 0, 255);
            a = MathUtils.Clamp(a, 0, 255);

            return new Color32((byte)r, (byte)g, (byte)b, (byte)a);
        }

        // IFormattable
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            return $"R: {R}, G: {G}, B: {B}, A: {A}";
        }

        public override string ToString() => ToString(null, CultureInfo.InvariantCulture);

        // IParseable<Color32>
        public static Color32 Parse(string s, IFormatProvider? provider)
        {
            if (TryParse(s, provider, out var result))
                return result;
            throw new FormatException($"Cannot parse '{s}' as Color32");
        }

        public static bool TryParse(string? s, IFormatProvider? provider, out Color32 result)
        {
            result = Black;

            if (string.IsNullOrWhiteSpace(s))
                return false;

            try
            {
                var parts = s.Split(',');

                if (parts.Length != 4)
                    return false;

                byte r = 0, g = 0, b = 0, a = 255;

                foreach (var part in parts)
                {
                    var kv = part.Split(':');
                    if (kv.Length != 2)
                        return false;

                    var key = kv[0].Trim();
                    var value = kv[1].Trim();

                    if (!byte.TryParse(value, NumberStyles.Integer, provider, out var byteValue))
                        return false;

                    switch (key)
                    {
                        case "R": r = byteValue; break;
                        case "G": g = byteValue; break;
                        case "B": b = byteValue; break;
                        case "A": a = byteValue; break;
                        default: return false;
                    }
                }

                result = new Color32(r, g, b, a);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}