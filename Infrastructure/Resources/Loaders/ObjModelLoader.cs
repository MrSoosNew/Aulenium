using Core.Resources.Data.Geometries;
using Core.Resources.Loaders;
using Math.Bounds;
using Math.Color;
using Math.Vectors;
using System.Diagnostics;
using System.Globalization;

namespace Infrastructure.Resources.Loaders
{
    public class ObjModelLoader : IModelLoader
    {
        private const string VertexPrefix = "v";
        private const string TexCoordPrefix = "vt";
        private const string NormalPrefix = "vn";
        private const string FacePrefix = "f";
        private const string CommentPrefix = "#";

        private const int Vector3Components = 3;
        private const int Vector2Components = 2;
        private const int ObjIndexOffset = 1;

        public MeshData LoadModel(string path)
        {
            var lines = File.ReadAllLines(path);

            var positions = new List<Vector3>();
            var normals = new List<Vector3>();
            var texCoords = new List<Vector2>();

            var vertices = new List<Vertex>();
            var indices = new List<int>();
            var vertexMap = new Dictionary<string, int>();

            foreach (var line in lines)
            {
                ProcessLine(line, positions, normals, texCoords, vertices, indices, vertexMap);
            }

            return new MeshData
            {
                Vertices = vertices.ToArray(),
                Indices = indices.ToArray(),
                Bounds = CalculateBounds(vertices)
            };
        }

        private static void ProcessLine(
            string line,
            List<Vector3> positions,
            List<Vector3> normals,
            List<Vector2> texCoords,
            List<Vertex> vertices,
            List<int> indices,
            Dictionary<string, int> vertexMap)
        {
            var trimmed = line.Trim();

            if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith(CommentPrefix))
                return;

            var parts = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
                return;

            switch (parts[0])
            {
                case VertexPrefix: ParsePosition(parts, positions); break;
                case TexCoordPrefix: ParseTexCoord(parts, texCoords); break;
                case NormalPrefix: ParseNormal(parts, normals); break;
                case FacePrefix: ParseFace(parts, positions, normals, texCoords, vertices, indices, vertexMap); break;
            }
        }

        private static void ParsePosition(string[] parts, List<Vector3> positions)
        {
            if (parts.Length < Vector3Components + ObjIndexOffset)
                return;

            positions.Add(new Vector3(
                float.Parse(parts[1], CultureInfo.InvariantCulture),
                float.Parse(parts[2], CultureInfo.InvariantCulture),
                float.Parse(parts[3], CultureInfo.InvariantCulture)
            ));
        }

        private static void ParseTexCoord(string[] parts, List<Vector2> texCoords)
        {
            if (parts.Length < Vector2Components + ObjIndexOffset)
                return;

            texCoords.Add(new Vector2(
                float.Parse(parts[1], CultureInfo.InvariantCulture),
                float.Parse(parts[2], CultureInfo.InvariantCulture)
            ));
        }

        private static void ParseNormal(string[] parts, List<Vector3> normals)
        {
            if (parts.Length < Vector3Components + ObjIndexOffset)
                return;

            normals.Add(new Vector3(
                float.Parse(parts[1], CultureInfo.InvariantCulture),
                float.Parse(parts[2], CultureInfo.InvariantCulture),
                float.Parse(parts[3], CultureInfo.InvariantCulture)
            ));
        }

        private static void ParseFace(
            string[] parts,
            List<Vector3> positions,
            List<Vector3> normals,
            List<Vector2> texCoords,
            List<Vertex> vertices,
            List<int> indices,
            Dictionary<string, int> vertexMap)
        {
            var faceIndices = new List<int>();

            for (int i = ObjIndexOffset; i < parts.Length; i++)
            {
                var vertexIndex = ParseVertexIndex(parts[i], positions, normals, texCoords, vertices, vertexMap);
                faceIndices.Add(vertexIndex);
            }

            TriangulateFace(faceIndices, indices);
        }

        private static void TriangulateFace(List<int> faceIndices, List<int> indices)
        {
            for (int i = 1; i < faceIndices.Count - 1; i++)
            {
                indices.Add(faceIndices[0]);
                indices.Add(faceIndices[i]);
                indices.Add(faceIndices[i + 1]);
            }
        }

        private static int ParseVertexIndex(
            string vertexData,
            List<Vector3> positions,
            List<Vector3> normals,
            List<Vector2> texCoords,
            List<Vertex> vertices,
            Dictionary<string, int> vertexMap)
        {
            if (vertexMap.TryGetValue(vertexData, out int cachedIndex))
                return cachedIndex;

            var parts = vertexData.Split('/');

            var position = GetPosition(parts, positions);
            var texCoord = GetTexCoord(parts, texCoords);
            var normal = GetNormal(parts, normals);

            var vertex = new Vertex(position, normal, Vector3.UnitY, texCoord, Color32.White);

            int newIndex = vertices.Count;
            vertices.Add(vertex);
            vertexMap[vertexData] = newIndex;

            return newIndex;
        }

        private static Vector3 GetPosition(string[] parts, List<Vector3> positions)
        {
            return TryGetIndex(parts, 0, positions.Count, out int index) ? positions[index] : Vector3.Zero;
        }

        private static Vector2 GetTexCoord(string[] parts, List<Vector2> texCoords)
        {
            return TryGetIndex(parts, 1, texCoords.Count, out int index) ? texCoords[index] : Vector2.Zero;
        }

        private static Vector3 GetNormal(string[] parts, List<Vector3> normals)
        {
            return TryGetIndex(parts, 2, normals.Count, out int index) ? normals[index] : Vector3.Zero;
        }

        private static bool TryGetIndex(string[] parts, int partIndex, int listCount, out int resolvedIndex)
        {
            resolvedIndex = 0;

            if (parts.Length <= partIndex || string.IsNullOrEmpty(parts[partIndex]))
                return false;

            if (!int.TryParse(parts[partIndex], out int objIndex))
                return false;

            resolvedIndex = objIndex - ObjIndexOffset;
            return resolvedIndex >= 0 && resolvedIndex < listCount;
        }

        private static Bound CalculateBounds(List<Vertex> vertices)
        {
            if (vertices.Count == 0)
                return new Bound(Vector3.Zero, Vector3.Zero);

            var bounds = Bound.Empty;
            foreach (var vertex in vertices)
            {
                bounds = bounds.EncapsulatePoint(vertex.Position);
            }

            return bounds;
        }
    }
}