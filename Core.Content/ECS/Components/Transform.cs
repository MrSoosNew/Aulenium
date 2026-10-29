using Core.ECS;
using Core.Math.Quaternions;
using Core.Math.Vectors;

namespace Core.Content.ECS.Components
{
    public struct Transform(Vector3 position, Quaternion rotation, Vector3 scale) : IComponent
    {
        public Vector3 Position = position;
        public Quaternion Rotation = rotation;
        public Vector3 Scale = scale;
    }
}