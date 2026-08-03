using Core.Render.Data.Buffers;
using Core.Render.Data.Meshes;
using Core.Resources.Data.Geometries;
using Core.Resources.Factories;
using Infrastructure.Render.DirectX11.Data.Meshes;
using Math.Utilities;
using Math.Vectors;

namespace Infrastructure.Render.DirectX11.Factories
{
    public class D3D11MeshFactory : IMeshFactory
    {
        private const float DegenerateThreshold = 0.0001f;

        public IMesh CreateRenderMesh(IBuffer vertexBuffer, IBuffer indexBuffer)
        {
            return new D3D11Mesh(vertexBuffer, indexBuffer);
        }

        public MeshData ProcessMeshData(MeshData rawData)
        {
            if (!IsValidMeshData(rawData))
                return rawData;

            var processedVertices = CalculateTangents(rawData.Vertices, rawData.Indices);

            return new MeshData
            {
                Vertices = processedVertices,
                Indices = rawData.Indices,
                Bounds = rawData.Bounds
            };
        }

        private static bool IsValidMeshData(MeshData data)
        {
            return data.Vertices != null && data.Indices != null;
        }

        private static Vertex[] CalculateTangents(Vertex[] vertices, int[] indices)
        {
            var accumulatedTangents = AccumulateTangentsFromTriangles(vertices, indices);

            return OrthogonalizeAndNormalizeTangents(vertices, accumulatedTangents);
        }

        private static Vector3[] AccumulateTangentsFromTriangles(Vertex[] vertices, int[] indices)
        {
            var accumulatedTangents = new Vector3[vertices.Length];

            for (int i = 0; i < indices.Length; i += 3)
            {
                AccumulateTangentForTriangle(vertices, indices, i, accumulatedTangents);
            }

            return accumulatedTangents;
        }

        private static void AccumulateTangentForTriangle(Vertex[] vertices, int[] indices, int triangleStartIndex, Vector3[] accumulatedTangents)
        {
            int i0 = indices[triangleStartIndex];
            int i1 = indices[triangleStartIndex + 1];
            int i2 = indices[triangleStartIndex + 2];

            Vertex v0 = vertices[i0];
            Vertex v1 = vertices[i1];
            Vertex v2 = vertices[i2];

            if (IsDegenerateTriangle(v0, v1, v2))
                return;

            Vector3 tangent = CalculateTriangleTangent(v0, v1, v2);

            accumulatedTangents[i0] += tangent;
            accumulatedTangents[i1] += tangent;
            accumulatedTangents[i2] += tangent;
        }

        private static bool IsDegenerateTriangle(Vertex v0, Vertex v1, Vertex v2)
        {
            Vector2 deltaUV1 = v1.TexCoord - v0.TexCoord;
            Vector2 deltaUV2 = v2.TexCoord - v0.TexCoord;
            float determinant = deltaUV1.X * deltaUV2.Y - deltaUV2.X * deltaUV1.Y;

            return MathUtils.Abs(determinant) < DegenerateThreshold;
        }

        private static Vector3 CalculateTriangleTangent(Vertex v0, Vertex v1, Vertex v2)
        {
            Vector3 edge1 = v1.Position - v0.Position;
            Vector3 edge2 = v2.Position - v0.Position;

            Vector2 deltaUV1 = v1.TexCoord - v0.TexCoord;
            Vector2 deltaUV2 = v2.TexCoord - v0.TexCoord;

            float determinant = deltaUV1.X * deltaUV2.Y - deltaUV2.X * deltaUV1.Y;
            float inverseDeterminant = 1.0f / determinant;

            return new Vector3(
                inverseDeterminant * (deltaUV2.Y * edge1.X - deltaUV1.Y * edge2.X),
                inverseDeterminant * (deltaUV2.Y * edge1.Y - deltaUV1.Y * edge2.Y),
                inverseDeterminant * (deltaUV2.Y * edge1.Z - deltaUV1.Y * edge2.Z)
            );
        }

        private static Vertex[] OrthogonalizeAndNormalizeTangents(Vertex[] vertices, Vector3[] accumulatedTangents)
        {
            var result = new Vertex[vertices.Length];

            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 normal = vertices[i].Normal;
                Vector3 tangent = accumulatedTangents[i];

                Vector3 orthogonalTangent = OrthogonalizeTangent(normal, tangent);
                Vector3 normalizedTangent = NormalizeTangentSafely(orthogonalTangent, normal);

                result[i] = CreateVertexWithTangent(vertices[i], normalizedTangent);
            }

            return result;
        }

        private static Vector3 OrthogonalizeTangent(Vector3 normal, Vector3 tangent)
        {
            return tangent - normal * Vector3.Dot(normal, tangent);
        }

        private static Vector3 NormalizeTangentSafely(Vector3 tangent, Vector3 normal)
        {
            if (HasValidLength(tangent))
            {
                return tangent.Normalized();
            }

            return CreateFallbackTangent(normal);
        }

        private static bool HasValidLength(Vector3 vector)
        {
            return vector.LengthSquared() > DegenerateThreshold;
        }

        private static Vector3 CreateFallbackTangent(Vector3 normal)
        {
            Vector3 perpendicular = Vector3.Cross(normal, Vector3.UnitY);

            if (!HasValidLength(perpendicular))
            {
                perpendicular = Vector3.Cross(normal, Vector3.UnitX);
            }

            return perpendicular.Normalized();
        }

        private static Vertex CreateVertexWithTangent(Vertex original, Vector3 tangent)
        {
            return new Vertex(
                original.Position,
                original.Normal,
                tangent,
                original.TexCoord,
                original.Color
            );
        }
    }
}