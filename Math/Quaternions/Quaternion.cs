using Math.Matrix;
using Math.Utilities;
using Math.Vectors;

namespace Math.Quaternions
{
    public readonly struct Quaternion : IEquatable<Quaternion>
    {
        public readonly float X;
        public readonly float Y;
        public readonly float Z;
        public readonly float W;

        public Quaternion(float x, float y, float z, float w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }

        public float Length() => MathUtils.Sqrt(LengthSquared());
        public float LengthSquared() => X * X + Y * Y + Z * Z + W * W;
        public Quaternion Normalized()
        {
            float len = Length();

            return len > MathUtils.Epsilon ? this / len : Identity;
        }
        public Quaternion Conjugate() => new(-X, -Y, -Z, W);
        public Quaternion Inverse()
        {
            float lenSq = LengthSquared();

            if (lenSq < MathUtils.Epsilon) return Identity;

            return Conjugate() / lenSq;
        }
        public Vector3 RotateVector(Vector3 v)
        {
            var qv = new Quaternion(v.X, v.Y, v.Z, 0f);
            var result = this * qv * this.Inverse();

            return new Vector3(result.X, result.Y, result.Z);
        }

        public (float Yaw, float Pitch, float Roll) ToYawPitchRoll()
        {
            float siny_cosp = 2f * (W * Y - X * Z);
            float cosy_cosp = 1f - 2f * (Y * Y + Z * Z);
            float yaw = MathUtils.Atan2(siny_cosp, cosy_cosp);

            float sinp = 2f * (W * X + Y * Z);
            float pitch;

            if (MathUtils.Abs(sinp) >= 1f)
                pitch = MathUtils.CopySign(MathUtils.PI * 0.5f, sinp);
            else
                pitch = MathUtils.Asin(sinp);

            float sinr_cosp = 2f * (W * Z - X * Y);
            float cosr_cosp = 1f - 2f * (X * X + Y * Y);
            float roll = MathUtils.Atan2(sinr_cosp, cosr_cosp);

            return (yaw, pitch, roll);
        }

        public Vector3 Forward => RotateVector(new Vector3(0, 0, 1));
        public Vector3 Right => RotateVector(new Vector3(1, 0, 0));
        public Vector3 Up => RotateVector(new Vector3(0, 1, 0));

        public static Quaternion Zero => new(0, 0, 0, 0);
        public static Quaternion One => new(1, 1, 1, 1);
        public static Quaternion Identity => new(0, 0, 0, 1);

        public static Quaternion Lerp(Quaternion a, Quaternion b, float t)
        {
            Quaternion quat = new Quaternion(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t), MathUtils.Lerp(a.W, b.W, t));

            return quat;
        }
        public static Quaternion NormalizedLerp(Quaternion a, Quaternion b, float t)
        {
            Quaternion quat = Lerp(a, b, t);
            quat = quat.Normalized();

            return quat;
        }
        public static Quaternion Slerp(Quaternion a, Quaternion b, float t)
        {
            Quaternion quat;
            float dot = a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;

            if (dot < 0)
            {
                b = new(-b.X, -b.Y, -b.Z, -b.W);
                dot = -dot;
            }

            if (dot > 0.9995f)
                return NormalizedLerp(a, b, t);

            float theta0 = MathUtils.Acos(dot);
            float theta = theta0 * t;
            float sinTheta = MathUtils.Sin(theta);
            float sinTheta0 = MathUtils.Sin(theta0);

            float s0 = MathUtils.Cos(theta) - dot * sinTheta / sinTheta0;
            float s1 = sinTheta / sinTheta0;

            quat = new Quaternion(s0 * a.X + s1 * b.X, s0 * a.Y + s1 * b.Y, s0 * a.Z + s1 * b.Z, s0 * a.W + s1 * b.W);

            return quat;
        }
        public static Quaternion CreateFromAxisAngle(Vector3 axis, float angle)
        {
            float halfAngle = angle * 0.5f;
            float s = MathUtils.Sin(halfAngle);
            float c = MathUtils.Cos(halfAngle);

            return new(axis.X * s, axis.Y * s, axis.Z * s, c);
        }
        public static Quaternion CreateFromYawPitchRoll(float yaw, float pitch, float roll)
        {
            var yawQuat = CreateFromAxisAngle(Vector3.UnitY, yaw);
            var pitchQuat = CreateFromAxisAngle(Vector3.UnitX, pitch);
            var rollQuat = CreateFromAxisAngle(Vector3.UnitZ, roll);

            return yawQuat * pitchQuat * rollQuat;
        }

        public static Quaternion CreateFromLookAt(Vector3 direction, Vector3 up)
        {
            direction = direction.Normalized();

            var right = Vector3.Cross(up, direction).Normalized();
            up = Vector3.Cross(direction, right);

            var rotationMatrix = new Matrix4x4(
                right.X, right.Y, right.Z, 0,
                up.X, up.Y, up.Z, 0,
                direction.X, direction.Y, direction.Z, 0,
                0, 0, 0, 1
            );

            return CreateFromRotationMatrix(rotationMatrix);
        }

        public static Quaternion CreateFromRotationMatrix(Matrix4x4 matrix)
        {
            float trace = matrix.M11 + matrix.M22 + matrix.M33;
            Quaternion q;

            if (trace > 0)
            {
                float s = 0.5f / MathF.Sqrt(trace + 1.0f);
                q = new Quaternion((matrix.M32 - matrix.M23) * s, (matrix.M13 - matrix.M31) * s, (matrix.M21 - matrix.M12) * s, 0.25f / s);
            }
            else
            {
                if (matrix.M11 > matrix.M22 && matrix.M11 > matrix.M33)
                {
                    float s = 2.0f * MathF.Sqrt(1.0f + matrix.M11 - matrix.M22 - matrix.M33);
                    q = new Quaternion(0.25f * s, (matrix.M12 + matrix.M21) / s, (matrix.M13 + matrix.M31) / s, (matrix.M32 - matrix.M23) / s);
                }
                else if (matrix.M22 > matrix.M33)
                {
                    float s = 2.0f * MathF.Sqrt(1.0f + matrix.M22 - matrix.M11 - matrix.M33);
                    q = new Quaternion((matrix.M12 + matrix.M21) / s, 0.25f * s, (matrix.M23 + matrix.M32) / s, (matrix.M13 - matrix.M31) / s);
                }
                else
                {
                    float s = 2.0f * MathF.Sqrt(1.0f + matrix.M33 - matrix.M11 - matrix.M22);
                    q = new Quaternion((matrix.M13 + matrix.M31) / s, (matrix.M23 + matrix.M32) / s, 0.25f * s, (matrix.M21 - matrix.M12) / s);
                }
            }

            return q;
        }

        public static Quaternion operator *(Quaternion a, Quaternion b)
        {
            float x = a.W * b.X + a.X * b.W + a.Y * b.Z - a.Z * b.Y;
            float y = a.W * b.Y - a.X * b.Z + a.Y * b.W + a.Z * b.X;
            float z = a.W * b.Z + a.X * b.Y - a.Y * b.X + a.Z * b.W;
            float w = a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z;

            return new(x, y, z, w);
        }
        public static Quaternion operator *(Quaternion q, float s) => new(q.X * s, q.Y * s, q.Z * s, q.W * s);
        public static Quaternion operator /(Quaternion q, float s)
        {
            if (s == 0f) return Zero;

            float inv = 1f / s;

            return new(q.X * inv, q.Y * inv, q.Z * inv, q.W * inv);
        }
        public static bool operator ==(Quaternion a, Quaternion b) => a.X == b.X && a.Y == b.Y && a.Z == b.Z && a.W == b.W;
        public static bool operator !=(Quaternion a, Quaternion b) => !(a == b);

        public bool Equals(Quaternion other) => this == other;
        public override bool Equals(object obj) => obj is Quaternion other && Equals(other);
        public override int GetHashCode()
        {
            var hash = new HashCode();

            hash.Add(X); hash.Add(Y); hash.Add(Z); hash.Add(W);

            return hash.ToHashCode();
        }
        public override string ToString() => $"({X}, {Y}, {Z}, {W})";
    }
}