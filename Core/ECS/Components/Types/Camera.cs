using Core.ECS.Components;
using Math.Matrix;
using Math.Vectors;

namespace Core.ECS.Components.Types
{
    public struct Camera : IComponent
    {
        public float Fov;
        public float NearPlane;
        public float FarPlane;

        public Camera(float fov, float nearPlane, float farPlane)
        {
            Fov = fov;
            NearPlane = nearPlane;
            FarPlane = farPlane;
        }

        public static Camera Default()
        {
            return new Camera(90, 0.1f, 1);
        }
    }

    public struct CameraState : IComponent
    {
        public Vector3 WorldPosition;
        public Matrix4x4 ViewMatrix;
        public Matrix4x4 ProjectionMatrix;
        public Matrix4x4 ViewProjectionMatrix;

        public CameraState(Vector3 worldPosition, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, Matrix4x4 viewProjectionMatrix)
        {
            WorldPosition = worldPosition;
            ViewMatrix = viewMatrix;
            ProjectionMatrix = projectionMatrix;
            ViewProjectionMatrix = viewProjectionMatrix;
        }

        public static CameraState Default()
        {
            return new CameraState(Vector3.Zero, Matrix4x4.Identity, Matrix4x4.Identity, Matrix4x4.Identity);
        }
    }

    public struct ActiveCamera : IComponent
    {

    }
}