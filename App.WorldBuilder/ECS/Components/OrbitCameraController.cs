using Core.ECS;
using Core.Math.Vectors;

namespace App.WorldEditor.ECS.Components
{
    public struct OrbitCameraController(float sensitivity, float minDistance, float maxDistance, float zoomSpeed, float panSpeed, float maxPitch) : IComponent
    {
        public float Sensitivity = sensitivity;
        public float MinDistance = minDistance;
        public float MaxDistance = maxDistance;
        public float ZoomSpeed = zoomSpeed;
        public float PanSpeed = panSpeed;
        public float MaxPitch = maxPitch;
    }

    public struct OrbitCameraState(Vector3 target, float distance, float yaw, float pitch) : IRuntimeComponent
    {
        public Vector3 Target = target;
        public float Distance = distance;
        public float Yaw = yaw;
        public float Pitch = pitch;
    }
}
