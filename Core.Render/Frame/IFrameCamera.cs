using Core.Math.Matrix;
using Core.Math.Vectors;

namespace Core.Render.Frame
{
    public interface IFrameCamera
    {
        Matrix4x4 ViewMatrix { get; }
        Matrix4x4 ProjectionMatrix { get; }
        Matrix4x4 ViewProjectionMatrix { get; }
        Vector3 WorldPosition { get; }
        float NearPlane { get; }
        float FarPlane { get; }
        float Fov { get; }
    }
}