using Math.Bounds;

namespace Core.Resources.Data.Geometries
{
    public struct MeshData
    {
        public Vertex[] Vertices { get; set; }
        public int[] Indices { get; set; }
        public Bound Bounds { get; set; }
    }

    public class Mesh : IResource
    {
        public string Key { get; set; }
        public MeshData Data { get; set; }
    }
}