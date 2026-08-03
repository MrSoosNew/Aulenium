using Math.Utilities;

namespace Math.Vectors
{
    public readonly struct Vector2 : IEquatable<Vector2>
    {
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
            if (s == 0f) return Zero;

            float inv = 1f / s;

            return new(a.X * inv, a.Y * inv);
        }
        public static Vector2 operator - (Vector2 a) => new(-a.X, -a.Y);
        public static bool operator == (Vector2 a, Vector2 b) => a.X == b.X && a.Y == b.Y;
        public static bool operator != (Vector2 a, Vector2 b) => !(a == b);

        public bool Equals(Vector2 other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is Vector2 other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(X, Y);
        public override string ToString() => $"({X}, {Y})";
    }
}