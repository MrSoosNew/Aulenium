using Core.Math.Utilities;
using System.Globalization;

namespace Core.Math.Vectors
{
    public readonly record struct Vector2 : IParsable<Vector2>, IFormattable
    {
        private static readonly char[] separator = [',', ' ', '\t', '\n', '\r'];

        public readonly float X;
        public readonly float Y;

        public Vector2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public Vector2(float value)
        {
            X = value;
            Y = value;
        }

        public float Length() => MathUtils.Sqrt(LengthSquared());

        public float LengthSquared() => X * X + Y * Y;

        public Vector2 Normalized()
        {
            var vectorLength = Length();

            return vectorLength > MathUtils.Epsilon ? this / vectorLength : Zero;
        }

        public float GetAxis(int axis)
        {
            return axis switch
            {
                0 => X,
                1 => Y,
                _ => throw new ArgumentOutOfRangeException(nameof(axis)),
            };
        }

        public static Vector2 Zero => new(0, 0);

        public static Vector2 One => new(1, 1);

        public static Vector2 UnitX => new(1, 0);

        public static Vector2 UnitY => new(0, 1);

        public static float Dot(Vector2 a, Vector2 b) => a.X * b.X + a.Y * b.Y;

        public static float Cross(Vector2 a, Vector2 b) => a.X * b.Y - a.Y * b.X;

        public static float Distance(Vector2 a, Vector2 b) => (a - b).Length();

        public static float DistanceSquared(Vector2 a, Vector2 b) => (a - b).LengthSquared();

        public static Vector2 Lerp(Vector2 a, Vector2 b, float t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t));

        public static Vector2 Clamp(Vector2 value, Vector2 min, Vector2 max) => new(MathUtils.Clamp(value.X, min.X, max.X), MathUtils.Clamp(value.Y, min.Y, max.Y));
        
        public static Vector2 Min(Vector2 a, Vector2 b) => new(MathUtils.Min(a.X, b.X), MathUtils.Min(a.Y, b.Y));

        public static Vector2 Max(Vector2 a, Vector2 b) => new(MathUtils.Max(a.X, b.X), MathUtils.Max(a.Y, b.Y));

        public static Vector2 operator + (Vector2 a, Vector2 b) => new(a.X + b.X, a.Y + b.Y);

        public static Vector2 operator - (Vector2 a, Vector2 b) => new(a.X - b.X, a.Y - b.Y);

        public static Vector2 operator * (Vector2 a, float s) => new(a.X * s, a.Y * s);

        public static Vector2 operator * (float s, Vector2 a) => new(a.X * s, a.Y * s);

        public static Vector2 operator / (Vector2 a, float s)

        {
            if (s == 0f) 
                return Zero;

            float inv = 1f / s;

            return new(a.X * inv, a.Y * inv);
        }

        public static Vector2 operator - (Vector2 a) => new(-a.X, -a.Y);

        // IFormattable
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            formatProvider ??= CultureInfo.InvariantCulture;
            return $"X: {X.ToString(format, formatProvider)}, " +
                   $"Y: {Y.ToString(format, formatProvider)}";
        }

        public override string ToString() => ToString(null, CultureInfo.InvariantCulture);

        // IParseable<Vector2>
        public static Vector2 Parse(string s, IFormatProvider? provider)
        {
            if (TryParse(s, provider, out var result))
                return result;
            throw new FormatException($"Cannot parse '{s}' as Vector2");
        }

        public static bool TryParse(string? s, IFormatProvider? provider, out Vector2 result)
        {
            result = Zero;

            if (string.IsNullOrWhiteSpace(s))
                return false;

            provider ??= CultureInfo.InvariantCulture;

            try
            {
                var parts = s.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2)
                    return false;

                float x = 0, y = 0;

                foreach (var part in parts)
                {
                    var kv = part.Split(':');
                    if (kv.Length != 2)
                        return false;

                    var key = kv[0].Trim().ToUpperInvariant();
                    var value = kv[1].Trim();

                    if (!float.TryParse(value, NumberStyles.Float, provider, out var floatValue))
                        return false;

                    switch (key)
                    {
                        case "X": x = floatValue; break;
                        case "Y": y = floatValue; break;
                        default: return false;
                    }
                }

                result = new Vector2(x, y);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}