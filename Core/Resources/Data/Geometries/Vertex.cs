using Math.Color;
using Math.Vectors;
using System.Runtime.InteropServices;

namespace Core.Resources.Data.Geometries
{
    public readonly struct Vertex
    {
        public readonly Vector3 Position;
        public readonly Vector3 Normal;
        public readonly Vector3 Tangent;
        public readonly Vector2 TexCoord;
        public readonly Color32 Color;

        public Vertex(Vector3 position, Vector3 normal, Vector3 tangent, Vector2 texCoord, Color32 color)
        {
            Position = position;
            Normal = normal;
            Tangent = tangent;
            TexCoord = texCoord;
            Color = color;
        }

        public override string ToString()
        {
            return $"Pos: {Position}, " +
                   $"N: {Normal}, " +
                   $"Tan: {Tangent}, " +
                   $"UV: {TexCoord}, " +
                   $"Col: {Color}";
        }
    }
}