using Core.Math.Utilities;
using Core.Math.Vectors;
using System.Globalization;

namespace Core.Math.Color
{
    public readonly record struct ColorHDR : IParsable<ColorHDR>, IFormattable
    {
        public readonly float R;
        public readonly float G;
        public readonly float B;
        public readonly float A;

        public ColorHDR(float r, float g, float b, float a)
        {
            R = r; G = g; B = b; A = a;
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

        public static ColorHDR White => new(1f, 1f, 1f, 1f);
        public static ColorHDR Black => new(0, 0, 0, 1f);
        public static ColorHDR Red => new(1f, 0, 0, 1f);
        public static ColorHDR Green => new(0, 1f, 0, 1f);
        public static ColorHDR Blue => new(0, 0, 1f, 1f);
        public static ColorHDR Yellow => new(1f, 1f, 0f, 1f);
        public static ColorHDR Purple => new(1f, 0f, 1f, 1f);
        public static ColorHDR Cyan => new(0f, 1f, 1f, 1f);

        public static ColorHDR FromColor32(Color32 color)
        {
            return new ColorHDR(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f);
        }

        public static ColorHDR operator *(float s, ColorHDR a) => new(a.R * s, a.G * s, a.B * s, a.A * s);
        public static ColorHDR operator *(ColorHDR a, float s) => new(a.R * s, a.G * s, a.B * s, a.A * s);

        // IFormattable
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            formatProvider ??= CultureInfo.InvariantCulture;
            return $"R: {R.ToString(format, formatProvider)}, " +
                   $"G: {G.ToString(format, formatProvider)}, " +
                   $"B: {B.ToString(format, formatProvider)}, " +
                   $"A: {A.ToString(format, formatProvider)}";
        }

        public override string ToString() => ToString(null, CultureInfo.InvariantCulture);

        // IParseable<ColorHDR>
        public static ColorHDR Parse(string s, IFormatProvider? provider)
        {
            if (TryParse(s, provider, out var result))
                return result;
            throw new FormatException($"Cannot parse '{s}' as ColorHDR");
        }

        public static bool TryParse(string? s, IFormatProvider? provider, out ColorHDR result)
        {
            result = Black;

            if (string.IsNullOrWhiteSpace(s))
                return false;

            provider ??= CultureInfo.InvariantCulture;

            try
            {
                var parts = s.Split(',');

                if (parts.Length != 4)
                    return false;

                float r = 0, g = 0, b = 0, a = 1;

                foreach (var part in parts)
                {
                    var kv = part.Split(':');
                    if (kv.Length != 2)
                        return false;

                    var key = kv[0].Trim();
                    var value = kv[1].Trim();

                    if (!float.TryParse(value, NumberStyles.Float, provider, out var floatValue))
                        return false;

                    switch (key)
                    {
                        case "R": 
                            r = floatValue; 
                            break;
                        case "G": 
                            g = floatValue; 
                            break;
                        case "B": 
                            b = floatValue; 
                            break;
                        case "A": 
                            a = floatValue; 
                            break;
                        default: 
                            return false;
                    }
                }

                result = new ColorHDR(r, g, b, a);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}