using Core.ECS.Components;
using Math.Matrix;

namespace Content.ECS.Components
{
    public struct WorldTransform(Matrix4x4 matrix) : IComponent
    {
        public Matrix4x4 Matrix = matrix;
    }
}