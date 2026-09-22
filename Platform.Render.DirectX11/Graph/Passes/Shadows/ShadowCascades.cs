using Core.Math.Matrix;
using Core.Math.Utilities;
using Core.Math.Vectors;
using System.Diagnostics;

namespace Platform.Render.DirectX11.Graph.Passes.Shadows
{
    public static class ShadowCascades
    {
        public static float[] CalculateSplitDepths(float near, float far, int count, float lambda)
        {
            var splits = new float[count];
            float ratio = far / near;
            float range = far - near;
            float invCount = 1f / count;

            for (int i = 0; i < count; i++)
            {
                float clip = (i + 1f) * invCount;
                splits[i] = MathUtils.Lerp(near + range * clip, near * MathUtils.Pow(ratio, clip), lambda);
            }

            return splits;
        }

        public static Vector3[] GetFrustumSliceCorners(Matrix4x4 inverseVP, float start, float end, float camNear, float camFar)
        {
            var corners = new Vector3[8];
            float z0 = DepthToNdcZ(start, camNear, camFar);
            float z1 = DepthToNdcZ(end, camNear, camFar);

            for (int i = 0; i < 8; i++)
            {
                float x = (i & 1) == 0 ? -1 : 1;
                float y = (i & 2) == 0 ? -1 : 1;
                float z = (i & 4) == 0 ? z0 : z1;

                corners[i] = inverseVP.TransformPosition(new Vector3(x, y, z));
            }

            return corners;
        }

        public static Matrix4x4 CalculateCascadeViewProjection(Vector3[] corners, Vector3 cameraPosition, Vector3 lightDir, float resolution, int cascadeIndex)
        {
            Vector3 center = Vector3.Zero;
            foreach (var c in corners)
                center += c;

            center *= 0.125f;

            float radius = 0f;
            foreach (var c in corners)
                radius = MathUtils.Max(radius, (c - center).Length());

            radius = MathUtils.Ceiling(radius * 2f) * 0.5f;

            if (cascadeIndex == 0)
                center = cameraPosition + lightDir * 2f;

            var up = MathUtils.Abs(lightDir.Y) > 0.99f ? Vector3.UnitZ : Vector3.UnitY;
            var view = Matrix4x4.CreateLookAt(center - lightDir * radius * 3f, center, up);
            var centerLS = view.TransformPosition(center);

            float nearPlane = centerLS.Z - radius * 3;
            float farPlane = centerLS.Z + radius * 3;
            var ortho = Matrix4x4.CreateOrthographic(-radius, radius, -radius, radius, nearPlane, farPlane);

            var viewProj = view * ortho;
            float texelSize = (radius * 2f) / resolution;
            var origin = viewProj.TransformPosition(Vector3.Zero);

            float snapX = MathUtils.Round(origin.X / texelSize) * texelSize - origin.X;
            float snapY = MathUtils.Round(origin.Y / texelSize) * texelSize - origin.Y;

            viewProj = new Matrix4x4(
                viewProj.M11, viewProj.M12, viewProj.M13, viewProj.M14,
                viewProj.M21, viewProj.M22, viewProj.M23, viewProj.M24,
                viewProj.M31, viewProj.M32, viewProj.M33, viewProj.M34,
                viewProj.M41 + snapX, viewProj.M42 + snapY, viewProj.M43, viewProj.M44);

            return viewProj;
        }

        private static float DepthToNdcZ(float depth, float near, float far)
        {
            return far * (depth - near) / (depth * (far - near));
        }
    }
}