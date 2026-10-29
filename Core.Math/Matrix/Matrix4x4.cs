using Core.Math.Quaternions;
using Core.Math.Utilities;
using Core.Math.Vectors;
using System.Globalization;

namespace Core.Math.Matrix
{
    public readonly record struct Matrix4x4 : IParsable<Matrix4x4>, IFormattable
    {
        private static readonly char[] separator = [',', ' ', '\t', '\n', '\r'];

        public readonly float M11, M12, M13, M14;
        public readonly float M21, M22, M23, M24;
        public readonly float M31, M32, M33, M34;
        public readonly float M41, M42, M43, M44;

        public Matrix4x4(float m11, float m12, float m13, float m14,
                         float m21, float m22, float m23, float m24,
                         float m31, float m32, float m33, float m34,
                         float m41, float m42, float m43, float m44)
        {
            M11 = m11; M12 = m12; M13 = m13; M14 = m14;
            M21 = m21; M22 = m22; M23 = m23; M24 = m24;
            M31 = m31; M32 = m32; M33 = m33; M34 = m34;
            M41 = m41; M42 = m42; M43 = m43; M44 = m44;
        }

        public float Determinant()
        {
            float m34_m43 = M33 * M44 - M34 * M43;
            float m32_m44 = M32 * M44 - M34 * M42;
            float m32_m43 = M32 * M43 - M33 * M42;
            float m31_m44 = M31 * M44 - M34 * M41;
            float m31_m43 = M31 * M43 - M33 * M41;
            float m31_m42 = M31 * M42 - M32 * M41;

            float det1 = M11 * (M22 * m34_m43 - M23 * m32_m44 + M24 * m32_m43);
            float det2 = M12 * (M21 * m34_m43 - M23 * m31_m44 + M24 * m31_m43);
            float det3 = M13 * (M21 * m32_m44 - M22 * m31_m44 + M24 * m31_m42);
            float det4 = M14 * (M21 * m32_m43 - M22 * m31_m43 + M23 * m31_m42);

            return det1 - det2 + det3 - det4;
        }

        public Matrix4x4 Transpose() => new(M11, M21, M31, M41, M12, M22, M32, M42, M13, M23, M33, M43, M14, M24, M34, M44);

        public Matrix4x4 Inverse()
        {
            float det = Determinant();
            if (MathUtils.Abs(det) < MathUtils.Epsilon) 
                return Identity;

            float invDet = 1f / det;

            float m34_m43 = M33 * M44 - M34 * M43;
            float m32_m44 = M32 * M44 - M34 * M42;
            float m32_m43 = M32 * M43 - M33 * M42;
            float m31_m44 = M31 * M44 - M34 * M41;
            float m31_m43 = M31 * M43 - M33 * M41;
            float m31_m42 = M31 * M42 - M32 * M41;

            float m23_m44 = M23 * M44 - M24 * M43;
            float m22_m44 = M22 * M44 - M24 * M42;
            float m22_m43 = M22 * M43 - M23 * M42;
            float m21_m44 = M21 * M44 - M24 * M41;
            float m21_m43 = M21 * M43 - M23 * M41;
            float m21_m42 = M21 * M42 - M22 * M41;

            float m23_m34 = M23 * M34 - M24 * M33;
            float m22_m34 = M22 * M34 - M24 * M32;
            float m22_m33 = M22 * M33 - M23 * M32;
            float m21_m34 = M21 * M34 - M24 * M31;
            float m21_m33 = M21 * M33 - M23 * M31;
            float m21_m32 = M21 * M32 - M22 * M31;

            float m11 = (M22 * m34_m43 - M23 * m32_m44 + M24 * m32_m43) * invDet;
            float m12 = -(M12 * m34_m43 - M13 * m32_m44 + M14 * m32_m43) * invDet;
            float m13 = (M12 * m23_m44 - M13 * m22_m44 + M14 * m22_m43) * invDet;
            float m14 = -(M12 * m23_m34 - M13 * m22_m34 + M14 * m22_m33) * invDet;

            float m21 = -(M21 * m34_m43 - M23 * m31_m44 + M24 * m31_m43) * invDet;
            float m22 = (M11 * m34_m43 - M13 * m31_m44 + M14 * m31_m43) * invDet;
            float m23 = -(M11 * m23_m44 - M13 * m21_m44 + M14 * m21_m43) * invDet;
            float m24 = (M11 * m23_m34 - M13 * m21_m34 + M14 * m21_m33) * invDet;

            float m31 = (M21 * m32_m44 - M22 * m31_m44 + M24 * m31_m42) * invDet;
            float m32 = -(M11 * m32_m44 - M12 * m31_m44 + M14 * m31_m42) * invDet;
            float m33 = (M11 * m22_m44 - M12 * m21_m44 + M14 * m21_m42) * invDet;
            float m34 = -(M11 * m22_m34 - M12 * m21_m34 + M14 * m21_m32) * invDet;

            float m41 = -(M21 * m32_m43 - M22 * m31_m43 + M23 * m31_m42) * invDet;
            float m42 = (M11 * m32_m43 - M12 * m31_m43 + M13 * m31_m42) * invDet;
            float m43 = -(M11 * m22_m43 - M12 * m21_m43 + M13 * m21_m42) * invDet;
            float m44 = (M11 * m22_m33 - M12 * m21_m33 + M13 * m21_m32) * invDet;

            return new(m11, m12, m13, m14, m21, m22, m23, m24, m31, m32, m33, m34, m41, m42, m43, m44);
        }

        public Vector3 TransformPosition(Vector3 v)
        {
            float w = v.X * M14 + v.Y * M24 + v.Z * M34 + M44;
            float invW = 1f / w;

            float x = v.X * M11 + v.Y * M21 + v.Z * M31 + M41;
            float y = v.X * M12 + v.Y * M22 + v.Z * M32 + M42;
            float z = v.X * M13 + v.Y * M23 + v.Z * M33 + M43;

            return new(x * invW, y * invW, z * invW);
        }

        public Vector3 TransformDirection(Vector3 v)
        {
            float x = v.X * M11 + v.Y * M21 + v.Z * M31;
            float y = v.X * M12 + v.Y * M22 + v.Z * M32;
            float z = v.X * M13 + v.Y * M23 + v.Z * M33;

            return new(x, y, z);
        }

        public Vector3 TransformNormal(Vector3 v)
        {
            var m3 = new Matrix3x3(M11, M12, M13, M21, M22, M23, M31, M32, M33);
            var invT = m3.Inverse().Transpose();

            return invT * v;
        }

        public static Matrix4x4 Zero => new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

        public static Matrix4x4 One => new(1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1);

        public static Matrix4x4 Identity => new(1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1);

        public static Matrix4x4 Lerp(Matrix4x4 a, Matrix4x4 b, float t)
        {
            float m11 = MathUtils.Lerp(a.M11, b.M11, t);
            float m12 = MathUtils.Lerp(a.M12, b.M12, t);
            float m13 = MathUtils.Lerp(a.M13, b.M13, t);
            float m14 = MathUtils.Lerp(a.M14, b.M14, t);

            float m21 = MathUtils.Lerp(a.M21, b.M21, t);
            float m22 = MathUtils.Lerp(a.M22, b.M22, t);
            float m23 = MathUtils.Lerp(a.M23, b.M23, t);
            float m24 = MathUtils.Lerp(a.M24, b.M24, t);

            float m31 = MathUtils.Lerp(a.M31, b.M31, t);
            float m32 = MathUtils.Lerp(a.M32, b.M32, t);
            float m33 = MathUtils.Lerp(a.M33, b.M33, t);
            float m34 = MathUtils.Lerp(a.M34, b.M34, t);

            float m41 = MathUtils.Lerp(a.M41, b.M41, t);
            float m42 = MathUtils.Lerp(a.M42, b.M42, t);
            float m43 = MathUtils.Lerp(a.M43, b.M43, t);
            float m44 = MathUtils.Lerp(a.M44, b.M44, t);

            return new(m11, m12, m13, m14, m21, m22, m23, m24, m31, m32, m33, m34, m41, m42, m43, m44);
        }

        public static Matrix4x4 CreateTranslation(Vector3 position) => new(1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, position.X, position.Y, position.Z, 1);

        public static Matrix4x4 CreateScale(Vector3 scale) => new(scale.X, 0, 0, 0, 0, scale.Y, 0, 0, 0, 0, scale.Z, 0, 0, 0, 0, 1);

        public static Matrix4x4 CreateRotationX(float angle)
        {
            float cos = MathUtils.Cos(angle);
            float sin = MathUtils.Sin(angle);

            return new(1, 0, 0, 0, 0, cos, sin, 0, 0, -sin, cos, 0, 0, 0, 0, 1);
        }

        public static Matrix4x4 CreateRotationY(float angle)
        {
            float cos = MathUtils.Cos(angle);
            float sin = MathUtils.Sin(angle);

            return new(cos, 0, -sin, 0, 0, 1, 0, 0, sin, 0, cos, 0, 0, 0, 0, 1);
        }

        public static Matrix4x4 CreateRotationZ(float angle)
        {
            float cos = MathUtils.Cos(angle);
            float sin = MathUtils.Sin(angle);

            return new(cos, sin, 0, 0, -sin, cos, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1);
        }

        public static Matrix4x4 CreateLookAt(Vector3 eye, Vector3 target, Vector3 up)
        {
            Vector3 forward = (target - eye).Normalized();           // +Z
            Vector3 right = Vector3.Cross(up, forward).Normalized(); // +X
            Vector3 realUp = Vector3.Cross(forward, right);          // +Y

            return new Matrix4x4(
                right.X, realUp.X, forward.X, 0,
                right.Y, realUp.Y, forward.Y, 0,
                right.Z, realUp.Z, forward.Z, 0,
                -Vector3.Dot(right, eye), -Vector3.Dot(realUp, eye), -Vector3.Dot(forward, eye), 1
            );
        }

        public static Matrix4x4 CreatePerspective(float fov, float aspect, float near, float far)
        {
            float tanHalfFov = MathUtils.Tan(fov / 2f);

            float m11 = 1f / (aspect * tanHalfFov);  // X
            float m22 = 1f / tanHalfFov;             // Y
            float m33 = far / (far - near);          // Z
            float m34 = 1f;                          // W (для перспективной проекции)
            float m43 = -(near * far) / (far - near); // Перенос Z

            return new(
                m11, 0, 0, 0,
                0, m22, 0, 0,
                0, 0, m33, m34,
                0, 0, m43, 0
            );
        }

        public static Matrix4x4 CreateOrthographic(float left, float right, float bottom, float top, float near, float far)
        {
            float width = right - left;
            float height = top - bottom;
            float distance = far - near;

            float m11 = 2f / width;
            float m22 = 2f / height;
            float m33 = 1f / distance;
            float m14 = -(right + left) / width;
            float m24 = -(top + bottom) / height;
            float m34 = -near / distance;

            return new(m11, 0, 0, 0, 0, m22, 0, 0, 0, 0, m33, 0, m14, m24, m34, 1);
        }

        public static Matrix4x4 CreateBillboard(Vector3 objectPos, Vector3 cameraPos, Vector3 cameraUp)
        {
            Vector3 z = (objectPos - cameraPos).Normalized();
            Vector3 x = Vector3.Cross(cameraUp, z);

            if (x.LengthSquared() < MathUtils.Epsilon)
            {
                x = Vector3.Cross(Vector3.UnitX, z);
                if (x.LengthSquared() < MathUtils.Epsilon) 
                    x = Vector3.Cross(Vector3.UnitZ, z);
            }

            x = x.Normalized();
            Vector3 y = Vector3.Cross(z, x);

            return new(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, objectPos.X, objectPos.Y, objectPos.Z, 1);
        }

        public static Matrix4x4 CreateFromQuaternion(Quaternion q)
        {
            float xx = q.X * q.X;
            float yy = q.Y * q.Y;
            float zz = q.Z * q.Z;
            float xy = q.X * q.Y;
            float wz = q.Z * q.W;
            float xz = q.X * q.Z;
            float wy = q.Y * q.W;
            float yz = q.Y * q.Z;
            float wx = q.X * q.W;

            return new Matrix4x4(
                1.0f - 2.0f * (yy + zz), 2.0f * (xy + wz), 2.0f * (xz - wy), 0.0f,
                2.0f * (xy - wz), 1.0f - 2.0f * (xx + zz), 2.0f * (yz + wx), 0.0f,
                2.0f * (xz + wy), 2.0f * (yz - wx), 1.0f - 2.0f * (xx + yy), 0.0f,
                0.0f, 0.0f, 0.0f, 1.0f
            );
        }

        public static Matrix4x4 operator * (Matrix4x4 a, Matrix4x4 b)
        {
            float m11 = a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41;
            float m12 = a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42;
            float m13 = a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33 + a.M14 * b.M43;
            float m14 = a.M11 * b.M14 + a.M12 * b.M24 + a.M13 * b.M34 + a.M14 * b.M44;

            float m21 = a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41;
            float m22 = a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42;
            float m23 = a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33 + a.M24 * b.M43;
            float m24 = a.M21 * b.M14 + a.M22 * b.M24 + a.M23 * b.M34 + a.M24 * b.M44;

            float m31 = a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31 + a.M34 * b.M41;
            float m32 = a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32 + a.M34 * b.M42;
            float m33 = a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33 + a.M34 * b.M43;
            float m34 = a.M31 * b.M14 + a.M32 * b.M24 + a.M33 * b.M34 + a.M34 * b.M44;

            float m41 = a.M41 * b.M11 + a.M42 * b.M21 + a.M43 * b.M31 + a.M44 * b.M41;
            float m42 = a.M41 * b.M12 + a.M42 * b.M22 + a.M43 * b.M32 + a.M44 * b.M42;
            float m43 = a.M41 * b.M13 + a.M42 * b.M23 + a.M43 * b.M33 + a.M44 * b.M43;
            float m44 = a.M41 * b.M14 + a.M42 * b.M24 + a.M43 * b.M34 + a.M44 * b.M44;

            return new(m11, m12, m13, m14, m21, m22, m23, m24, m31, m32, m33, m34, m41, m42, m43, m44);
        }

        public static Vector4 operator *(Vector4 v, Matrix4x4 m)
        {
            float x = v.X * m.M11 + v.Y * m.M21 + v.Z * m.M31 + v.W * m.M41;
            float y = v.X * m.M12 + v.Y * m.M22 + v.Z * m.M32 + v.W * m.M42;
            float z = v.X * m.M13 + v.Y * m.M23 + v.Z * m.M33 + v.W * m.M43;
            float w = v.X * m.M14 + v.Y * m.M24 + v.Z * m.M34 + v.W * m.M44;

            return new(x, y, z, w);
        }

        // IFormattable
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            formatProvider ??= CultureInfo.InvariantCulture;
            return $"[{M11.ToString(format, formatProvider)}, {M12.ToString(format, formatProvider)}, {M13.ToString(format, formatProvider)}, {M14.ToString(format, formatProvider)}] " +
                   $"[{M21.ToString(format, formatProvider)}, {M22.ToString(format, formatProvider)}, {M23.ToString(format, formatProvider)}, {M24.ToString(format, formatProvider)}] " +
                   $"[{M31.ToString(format, formatProvider)}, {M32.ToString(format, formatProvider)}, {M33.ToString(format, formatProvider)}, {M34.ToString(format, formatProvider)}] " +
                   $"[{M41.ToString(format, formatProvider)}, {M42.ToString(format, formatProvider)}, {M43.ToString(format, formatProvider)}, {M44.ToString(format, formatProvider)}]";
        }

        public override string ToString() => ToString(null, CultureInfo.InvariantCulture);

        // IParseable<Matrix4x4>
        public static Matrix4x4 Parse(string s, IFormatProvider? provider)
        {
            if (TryParse(s, provider, out var result))
                return result;
            throw new FormatException($"Cannot parse '{s}' as Matrix4x4");
        }

        public static bool TryParse(string? s, IFormatProvider? provider, out Matrix4x4 result)
        {
            result = Identity;

            if (string.IsNullOrWhiteSpace(s))
                return false;

            provider ??= CultureInfo.InvariantCulture;

            try
            {
                var cleaned = s.Replace("[", " ").Replace("]", " ");
                var parts = cleaned.Split(separator, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 16)
                    return false;

                var values = new float[16];
                for (int i = 0; i < 16; i++)
                {
                    if (!float.TryParse(parts[i].Trim(), NumberStyles.Float, provider, out values[i]))
                        return false;
                }

                result = new Matrix4x4(
                    values[0], values[1], values[2], values[3],
                    values[4], values[5], values[6], values[7],
                    values[8], values[9], values[10], values[11],
                    values[12], values[13], values[14], values[15]);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}