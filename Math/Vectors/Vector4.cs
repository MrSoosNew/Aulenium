using Math.Utilities;

namespace Math.Vectors
{
    public readonly struct Vector4 : IEquatable<Vector4>
    {
        public readonly float X;
        public readonly float Y;
        public readonly float Z;
        public readonly float W;

        public Vector4(float x, float y, float z, float w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }
        public Vector4(Vector3 vector, float value)
        {
            X = vector.X;
            Y = vector.Y;
            Z = vector.Z;
            W = value;
        }
        public Vector4(float value)
        {
            X = value;
            Y = value;
            Z = value;
            W = value;
        }

        public float Length() => MathUtils.Sqrt(LengthSquared());
        public float LengthSquared() => X * X + Y * Y + Z * Z + W * W;
        public Vector4 Normalized()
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
                3 => W,
                _ => throw new ArgumentOutOfRangeException(nameof(axis)),
            };
        }

        public static Vector4 Zero => new(0, 0, 0, 0);
        public static Vector4 One => new(1, 1, 1, 1);
        public static Vector4 UnitX => new(1, 0, 0, 0);
        public static Vector4 UnitY => new(0, 1, 0, 0);
        public static Vector4 UnitZ => new(0, 0, 1, 0);
        public static Vector4 UnitW => new(0, 0, 0, 1);

        public static float Dot(Vector4 a, Vector4 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
        public static Vector4 Cross(Vector4 a, Vector4 b, Vector4 c)
        {
            float x = a.Y * (b.Z * c.W - b.W * c.Z) - a.Z * (b.Y * c.W - b.W * c.Y) + a.W * (b.Y * c.Z - b.Z * c.Y);
            float y = -(a.X * (b.Z * c.W - b.W * c.Z) - a.Z * (b.X * c.W - b.W * c.X) + a.W * (b.X * c.Z - b.Z * c.X));
            float z = a.X * (b.Y * c.W - b.W * c.Y) - a.Y * (b.X * c.W - b.W * c.X) + a.W * (b.X * c.Y - b.Y * c.X);
            float w = -(a.X * (b.Y * c.Z - b.Z * c.Y) - a.Y * (b.X * c.Z - b.Z * c.X) + a.Z * (b.X * c.Y - b.Y * c.X));

            return new Vector4(x, y, z, w);
        }
        public static float Distance(Vector4 a, Vector4 b) => (a - b).Length();
        public static float DistanceSquared(Vector4 a, Vector4 b) => (a - b).LengthSquared();
        public static Vector4 Lerp(Vector4 a, Vector4 b, float t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t), MathUtils.Lerp(a.W, b.W, t));
        public static Vector4 Clamp(Vector4 value, Vector4 min, Vector4 max) => new(MathUtils.Clamp(value.X, min.X, max.X), MathUtils.Clamp(value.Y, min.Y, max.Y), MathUtils.Clamp(value.Z, min.Z, max.Z), MathUtils.Clamp(value.W, min.W, max.W));
        public static Vector4 Min(Vector4 a, Vector4 b) => new(MathUtils.Min(a.X, b.X), MathUtils.Min(a.Y, b.Y), MathUtils.Min(a.Z, b.Z), MathUtils.Min(a.W, b.W));
        public static Vector4 Max(Vector4 a, Vector4 b) => new(MathUtils.Max(a.X, b.X), MathUtils.Max(a.Y, b.Y), MathUtils.Max(a.Z, b.Z), MathUtils.Max(a.W, b.W));

        public static Vector4 operator + (Vector4 a, Vector4 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
        public static Vector4 operator - (Vector4 a, Vector4 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
        public static Vector4 operator * (Vector4 a, float s) => new(a.X * s, a.Y * s, a.Z * s, a.W * s);
        public static Vector4 operator * (float s, Vector4 a) => new(a.X * s, a.Y * s, a.Z * s, a.W * s);
        public static Vector4 operator / (Vector4 a, float s)
        {
            if (s == 0f) return Zero;

            float inv = 1f / s;

            return new(a.X * inv, a.Y * inv, a.Z * inv, a.W * inv);
        }
        public static Vector4 operator - (Vector4 a) => new(-a.X, -a.Y, -a.Z, -a.W);
        public static bool operator == (Vector4 a, Vector4 b) => a.X == b.X && a.Y == b.Y && a.Z == b.Z && a.W == b.W;
        public static bool operator != (Vector4 a, Vector4 b) => !(a == b);

        public bool Equals(Vector4 other) => X == other.X && Y == other.Y && Z == other.Z && W == other.W;
        public override bool Equals(object obj) => obj is Vector4 other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(X, Y, Z, W);
        public override string ToString() => $"({X}, {Y}, {Z}, {W})";
    }
}