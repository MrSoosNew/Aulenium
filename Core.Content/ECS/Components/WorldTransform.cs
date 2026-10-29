using Core.ECS;
using Core.Math.Matrix;

namespace Core.Content.ECS.Components
{
    public struct WorldTransform(Matrix4x4 matrix) : IRuntimeComponent
    {
        public Matrix4x4 Matrix = matrix;
    }
}