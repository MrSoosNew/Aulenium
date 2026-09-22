using Core.ECS.Components;

namespace App.TestApp.ECS.Components
{
    public struct CameraController(float currentYaw, float currentPitch, float sensitive, float moveSpeed, float boostMultiplier, float maxPitch) : IComponent
    {
        public float Sensitivity = sensitive;
        public float MoveSpeed = moveSpeed;
        public float BoostMultiplier = boostMultiplier;
        public float MaxPitch = maxPitch;
        public float CurrentYaw = currentYaw;
        public float CurrentPitch = currentPitch;
    }

    public struct FreeCamera : IComponent
    {

    }
}