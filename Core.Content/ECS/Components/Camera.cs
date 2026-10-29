using Core.ECS;
using Core.Math.Matrix;
using Core.Math.Vectors;

namespace Core.Content.ECS.Components
{
    public struct Camera(float fov, float nearPlane, float farPlane) : IComponent
    {
        public float Fov = fov;
        public float NearPlane = nearPlane;
        public float FarPlane = farPlane;
    }

    public struct CameraState(Vector3 worldPosition, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, Matrix4x4 viewProjectionMatrix) : IRuntimeComponent
    {
        public Vector3 WorldPosition = worldPosition;
        public Matrix4x4 ViewMatrix = viewMatrix;
        public Matrix4x4 ProjectionMatrix = projectionMatrix;
        public Matrix4x4 ViewProjectionMatrix = viewProjectionMatrix;
    }

    public struct ActiveCamera : IComponent
    {

    }
}