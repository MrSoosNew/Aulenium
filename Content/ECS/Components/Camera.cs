using Core.ECS.Components;
using Math.Matrix;
using Math.Vectors;

namespace Content.ECS.Components
{
    public struct Camera(float fov, float nearPlane, float farPlane) : IComponent
    {
        public float Fov = fov;
        public float NearPlane = nearPlane;
        public float FarPlane = farPlane;
    }

    public struct CameraState(Vector3 worldPosition, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, Matrix4x4 viewProjectionMatrix) : IComponent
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