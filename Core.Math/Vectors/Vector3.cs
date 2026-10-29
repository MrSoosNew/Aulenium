using Core.Math.Quaternions;
using Core.Math.Utilities;
using System.Globalization;

namespace Core.Math.Vectors
{
    public readonly record struct Vector3 : IParsable<Vector3>, IFormattable
    {
        private static readonly char[] separator = [',', ' ', '\t', '\n', '\r'];

        public readonly float X;
        public readonly float Y;
        public readonly float Z;

        public Vector3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public float Length() => MathUtils.Sqrt(LengthSquared());

        public float LengthSquared() => X * X + Y * Y + Z * Z;

        public Vector3 Normalized()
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
                2 => Z,
                _ => throw new ArgumentOutOfRangeException(nameof(axis)),
            };
        }

        public static Vector3 Zero => new(0, 0, 0);

        public static Vector3 One => new(1, 1, 1);

        public static Vector3 UnitX => new(1, 0, 0);

        public static Vector3 UnitY => new(0, 1, 0);

        public static Vector3 UnitZ => new(0, 0, 1);

        public static Vector3 Up => UnitY;
        public static Vector3 Down => -UnitY;
        public static Vector3 Forward => UnitZ;
        public static Vector3 Backward => -UnitZ;
        public static Vector3 Right => UnitX;
        public static Vector3 Left => -UnitX;

        public static float Dot(Vector3 a, Vector3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

        public static Vector3 Cross(Vector3 a, Vector3 b) 
        {
            float x = a.Y * b.Z - a.Z * b.Y;
            float y = a.Z * b.X - a.X * b.Z;
            float z = a.X * b.Y - a.Y * b.X;

            return new(x, y, z);
        }

        public static float Distance(Vector3 a, Vector3 b) => (a - b).Length();

        public static float DistanceSquared(Vector3 a, Vector3 b) => (a - b).LengthSquared();

        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t));
        
        public static Vector3 Clamp(Vector3 value, Vector3 min, Vector3 max) => new(MathUtils.Clamp(value.X, min.X, max.X), MathUtils.Clamp(value.Y, min.Y, max.Y), MathUtils.Clamp(value.Z, min.Z, max.Z));
        
        public static Vector3 Min(Vector3 a, Vector3 b) => new(MathUtils.Min(a.X, b.X), MathUtils.Min(a.Y, b.Y), MathUtils.Min(a.Z, b.Z));
        
        public static Vector3 Max(Vector3 a, Vector3 b) => new(MathUtils.Max(a.X, b.X), MathUtils.Max(a.Y, b.Y), MathUtils.Max(a.Z, b.Z));
        
        public static Vector3 Transform(Vector3 value, Quaternion rotation)
        {
            float x2 = rotation.X + rotation.X;
            float y2 = rotation.Y + rotation.Y;
            float z2 = rotation.Z + rotation.Z;

            float xx = rotation.X * x2;
            float yy = rotation.Y * y2;
            float zz = rotation.Z * z2;
            float xy = rotation.X * y2;
            float xz = rotation.X * z2;
            float yz = rotation.Y * z2;
            float wx = rotation.W * x2;
            float wy = rotation.W * y2;
            float wz = rotation.W * z2;

            return new Vector3(
                value.X * (1.0f - yy - zz) + value.Y * (xy - wz) + value.Z * (xz + wy),
                value.X * (xy + wz) + value.Y * (1.0f - xx - zz) + value.Z * (yz - wx),
                value.X * (xz - wy) + value.Y * (yz + wx) + value.Z * (1.0f - xx - yy)
            );
        }

        public static Vector3 operator + (Vector3 a, Vector3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

        public static Vector3 operator - (Vector3 a, Vector3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

        public static Vector3 operator * (Vector3 a, float s) => new(a.X * s, a.Y * s, a.Z * s);

        public static Vector3 operator * (float s, Vector3 a) => new(a.X * s, a.Y * s, a.Z * s);

        public static Vector3 operator / (Vector3 a, float s)
        {
            if (s == 0f) 
                return Zero;

            float inv = 1f / s;

            return new(a.X * inv, a.Y * inv, a.Z * inv);
        }

        public static Vector3 operator - (Vector3 a) => new(-a.X, -a.Y, -a.Z);

        // IFormattable
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            formatProvider ??= CultureInfo.InvariantCulture;
            return $"X: {X.ToString(format, formatProvider)}, " +
                   $"Y: {Y.ToString(format, formatProvider)}, " +
                   $"Z: {Z.ToString(format, formatProvider)}";
        }

        public override string ToString() => ToString(null, CultureInfo.InvariantCulture);

        // IParseable<Vector3>
        public static Vector3 Parse(string s, IFormatProvider? provider)
        {
            if (TryParse(s, provider, out var result))
                return result;
            throw new FormatException($"Cannot parse '{s}' as Vector3");
        }

        public static bool TryParse(string? s, IFormatProvider? provider, out Vector3 result)
        {
            result = Zero;

            if (string.IsNullOrWhiteSpace(s))
                return false;

            provider ??= CultureInfo.InvariantCulture;

            try
            {
                var parts = s.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 3)
                    return false;

                float x = 0, y = 0, z = 0;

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
                        case "Z": z = floatValue; break;
                        default: return false;
                    }
                }

                result = new Vector3(x, y, z);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}