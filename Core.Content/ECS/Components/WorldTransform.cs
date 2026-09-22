using Core.Math.Matrix;

namespace Core.ECS.Components
{
    public struct WorldTransform(Matrix4x4 matrix) : IRuntimeComponent
    {
        public Matrix4x4 Matrix = matrix;
    }
}