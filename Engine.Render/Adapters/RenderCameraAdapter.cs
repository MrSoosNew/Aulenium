using Core.ECS.Components;
using Core.Math.Matrix;
using Core.Math.Vectors;
using Core.Render.Frame;

namespace Engine.Render.Adapters
{
    public class RenderCameraAdapter : IFrameCamera
    {
        public Matrix4x4 ViewMatrix { get; private set; }
        public Matrix4x4 ProjectionMatrix { get; private set; }
        public Matrix4x4 ViewProjectionMatrix { get; private set; }
        public Vector3 WorldPosition { get; private set; }
        public float NearPlane { get; private set; }
        public float FarPlane { get; private set; }
        public float Fov { get; private set; }

        public void Update(in Camera config, in CameraState state, float aspect)
        {
            NearPlane = config.NearPlane;
            FarPlane = config.FarPlane;
            Fov = config.Fov;

            WorldPosition = state.WorldPosition;
            ViewMatrix = state.ViewMatrix;

            float aspectCorrection = 1.0f / aspect;
            var scaleMatrix = Matrix4x4.CreateScale(new Vector3(aspectCorrection, 1.0f, 1.0f));

            ProjectionMatrix = state.ProjectionMatrix * scaleMatrix;
            ViewProjectionMatrix = ViewMatrix * ProjectionMatrix;
        }
    }
}