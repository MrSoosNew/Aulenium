using Core.ECS.Components;
using Math.Matrix;

namespace Core.ECS.Components.Types
{
    public struct WorldTransform : IComponent
    {
        public Matrix4x4 Matrix;

        public WorldTransform(Matrix4x4 matrix)
        {
            Matrix = matrix;
        }

        public static WorldTransform Default() 
        { 
            return new WorldTransform(Matrix4x4.Identity); 
        }
    }
}