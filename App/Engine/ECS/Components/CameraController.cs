using Core.ECS.Components;

namespace App.Engine.ECS.Components
{
    public struct CameraController : IComponent
    {
        public float Sensitivity;
        public float MoveSpeed;
        public float BoostMultiplier;
        public float MaxPitch;
        public float CurrentYaw;
        public float CurrentPitch;

        public CameraController(float currentYaw, float currentPitch, float sensitive, float moveSpeed, float boostMultiplier, float maxPitch)
        {
            CurrentYaw = currentYaw;
            CurrentPitch = currentPitch;
            Sensitivity = sensitive;
            MoveSpeed = moveSpeed;
            BoostMultiplier = boostMultiplier;
            MaxPitch = maxPitch;
        }

        public static CameraController Default()
        {
            return new CameraController(0, 0, 0.01f, 5f, 2f, 89f);
        }
    }

    public struct FreeCamera : IComponent
    {

    }
}