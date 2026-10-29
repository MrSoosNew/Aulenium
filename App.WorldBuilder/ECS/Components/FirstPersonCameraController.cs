using Core.ECS;

namespace App.WorldEditor.ECS.Components
{
    public struct FirstPersonCameraController(float sensitive, float moveSpeed, float boostMultiplier, float maxPitch) : IComponent
    {
        public float Sensitivity = sensitive;
        public float MoveSpeed = moveSpeed;
        public float BoostMultiplier = boostMultiplier;
        public float MaxPitch = maxPitch;
    }

    public struct FirstPersonCameraState(float yaw, float pitch) : IRuntimeComponent
    {
        public float Yaw = yaw;
        public float Pitch = pitch;
    }
}