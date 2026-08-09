using Math.Bounds;

namespace Core.Resources.Data.Geometries
{
    public enum RenderPrimitiveTopology
    {
        TriangleList,
        TriangleStrip,
        LineList,
        LineStrip,
        PointList
    }

    public readonly record struct MeshMetaData
    {
        public readonly string MeshKey;
        public readonly RenderPrimitiveTopology Topology;
        public readonly bool AutoTangents;

        public MeshMetaData(string meshKey, RenderPrimitiveTopology topology, bool autoTangents)
        {
            MeshKey = meshKey;
            Topology = topology;
            AutoTangents = autoTangents;
        }
    }

    public readonly record struct MeshData
    {
        public readonly Vertex[] Vertices;
        public readonly int[] Indices;
        public readonly Bound Bounds;

        public MeshData(Vertex[] vertices, int[] indices, Bound bounds)
        {
            Vertices = vertices;
            Indices = indices;
            Bounds = bounds;
        }
    }

    public class Mesh(string key, MeshData data, MeshMetaData metaData) : IResource
    {
        public string Key { get; set; } = key;
        public MeshData Data { get; set; } = data;
        public MeshMetaData MetaData { get; set; } = metaData;
    }
}