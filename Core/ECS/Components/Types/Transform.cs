using Core.ECS.Components;
using Math.Quaternions;
using Math.Vectors;

namespace Core.ECS.Components.Types
{
    public struct Transform : IComponent
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Scale;

        public Transform(Vector3 position, Quaternion rotation, Vector3 scale)
        {
            Position = position;
            Rotation = rotation;
            Scale = scale;
        }

        public static Transform Default() 
        { 
            return new Transform(Vector3.Zero, Quaternion.Identity, Vector3.One); 
        }
    }
}