using Core.Math.Utilities;
using Core.Math.Vectors;
using System.Globalization;

namespace Core.Math.Matrix
{
    public readonly record struct Matrix3x3 : IParsable<Matrix3x3>, IFormattable
    {
        private static readonly char[] separator = [',', ' ', '\t', '\n', '\r'];

        public readonly float M11, M12, M13;
        public readonly float M21, M22, M23;
        public readonly float M31, M32, M33;

        public Matrix3x3(float m11, float m12, float m13,
                         float m21, float m22, float m23,
                         float m31, float m32, float m33)
        {
            M11 = m11; M12 = m12; M13 = m13;
            M21 = m21; M22 = m22; M23 = m23;
            M31 = m31; M32 = m32; M33 = m33;
        }

        public float Determinant()
        {
            float c1 = M22 * M33 - M23 * M32;
            float c2 = M21 * M33 - M23 * M31;
            float c3 = M21 * M32 - M22 * M31;

            return M11 * c1 - M12 * c2 + M13 * c3;
        }

        public Matrix3x3 Transpose() => new(M11, M21, M31, M12, M22, M32, M13, M23, M33);

        public Matrix3x3 Inverse()
        {
            float det = Determinant();
            if (MathUtils.Abs(det) < MathUtils.Epsilon) 
                return Identity;

            float invDet = 1f / det;

            float m11 = (M22 * M33 - M23 * M32) * invDet;
            float m12 = (M13 * M32 - M12 * M33) * invDet;
            float m13 = (M12 * M23 - M13 * M22) * invDet;

            float m21 = (M23 * M31 - M21 * M33) * invDet;
            float m22 = (M11 * M33 - M13 * M31) * invDet;
            float m23 = (M13 * M21 - M11 * M23) * invDet;

            float m31 = (M21 * M32 - M22 * M31) * invDet;
            float m32 = (M12 * M31 - M11 * M32) * invDet;
            float m33 = (M11 * M22 - M12 * M21) * invDet;

            return new(m11, m12, m13, m21, m22, m23, m31, m32, m33);
        }

        public static Matrix3x3 One => new(1, 1, 1, 1, 1, 1, 1, 1, 1);

        public static Matrix3x3 Zero => new(0, 0, 0, 0, 0, 0, 0, 0, 0);

        public static Matrix3x3 Identity => new(1, 0, 0, 0, 1, 0, 0, 0, 1);

        public static Matrix3x3 Lerp(Matrix3x3 a, Matrix3x3 b, float t)
        {
            float m11 = MathUtils.Lerp(a.M11, b.M11, t);
            float m12 = MathUtils.Lerp(a.M12, b.M12, t);
            float m13 = MathUtils.Lerp(a.M13, b.M13, t);

            float m21 = MathUtils.Lerp(a.M21, b.M21, t);
            float m22 = MathUtils.Lerp(a.M22, b.M22, t);
            float m23 = MathUtils.Lerp(a.M23, b.M23, t);

            float m31 = MathUtils.Lerp(a.M31, b.M31, t);
            float m32 = MathUtils.Lerp(a.M32, b.M32, t);
            float m33 = MathUtils.Lerp(a.M33, b.M33, t);

            return new(m11, m12, m13, m21, m22, m23, m31, m32, m33);
        }

        public static Matrix3x3 CreateScale(Vector3 scale) => new(scale.X, 0, 0, 0, scale.Y, 0, 0, 0, scale.Z);

        public static Matrix3x3 CreateRotationX(float angle)
        {
            float cos = MathUtils.Cos(angle);
            float sin = MathUtils.Sin(angle);

            return new(1, 0, 0, 0, cos, sin, 0, -sin, cos);
        }

        public static Matrix3x3 CreateRotationY(float angle)
        {
            float cos = MathUtils.Cos(angle);
            float sin = MathUtils.Sin(angle);

            return new(cos, 0, -sin, 0, 1, 0, sin, 0, cos);
        }

        public static Matrix3x3 CreateRotationZ(float angle)
        {
            float cos = MathUtils.Cos(angle);
            float sin = MathUtils.Sin(angle);

            return new(cos, sin, 0, -sin, cos, 0, 0, 0, 1);
        }

        public static Matrix3x3 operator * (Matrix3x3 a, Matrix3x3 b) 
        {
            float m11 = a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31;
            float m12 = a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32;
            float m13 = a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33;

            float m21 = a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31;
            float m22 = a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32;
            float m23 = a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33;

            float m31 = a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31;
            float m32 = a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32;
            float m33 = a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33;

            return new(m11, m12, m13, m21, m22, m23, m31, m32, m33);
        }

        public static Vector3 operator * (Matrix3x3 m, Vector3 v) 
        {
            float v1 = m.M11 * v.X + m.M12 * v.Y + m.M13 * v.Z;
            float v2 = m.M21 * v.X + m.M22 * v.Y + m.M23 * v.Z;
            float v3 = m.M31 * v.X + m.M32 * v.Y + m.M33 * v.Z;

            return new(v1, v2, v3);
        }

        // IFormattable
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            formatProvider ??= CultureInfo.InvariantCulture;
            return $"[{M11.ToString(format, formatProvider)}, {M12.ToString(format, formatProvider)}, {M13.ToString(format, formatProvider)}] " +
                   $"[{M21.ToString(format, formatProvider)}, {M22.ToString(format, formatProvider)}, {M23.ToString(format, formatProvider)}] " +
                   $"[{M31.ToString(format, formatProvider)}, {M32.ToString(format, formatProvider)}, {M33.ToString(format, formatProvider)}]";
        }

        public override string ToString() => ToString(null, CultureInfo.InvariantCulture);

        // IParseable<Matrix3x3>
        public static Matrix3x3 Parse(string s, IFormatProvider? provider)
        {
            if (TryParse(s, provider, out var result))
                return result;
            throw new FormatException($"Cannot parse '{s}' as Matrix3x3");
        }

        public static bool TryParse(string? s, IFormatProvider? provider, out Matrix3x3 result)
        {
            result = Identity;

            if (string.IsNullOrWhiteSpace(s))
                return false;

            provider ??= CultureInfo.InvariantCulture;

            try
            {
                var cleaned = s.Replace("[", " ").Replace("]", " ");
                var parts = cleaned.Split(separator, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 9)
                    return false;

                var values = new float[9];
                for (int i = 0; i < 9; i++)
                {
                    if (!float.TryParse(parts[i].Trim(), NumberStyles.Float, provider, out values[i]))
                        return false;
                }

                result = new Matrix3x3(
                    values[0], values[1], values[2],
                    values[3], values[4], values[5],
                    values[6], values[7], values[8]);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}