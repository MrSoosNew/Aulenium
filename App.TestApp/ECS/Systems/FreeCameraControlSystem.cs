using App.TestApp.ECS.Components;
using App.TestApp.Inputs;
using Core.ECS.Components;
using Core.ECS.Entities;
using Core.ECS.Systems;
using Core.Math.Quaternions;
using Core.Math.Utilities;
using Core.Math.Vectors;

namespace App.TestApp.ECS.Systems
{
    public class FreeCameraControlSystem(IInputReader inputReader, uint priority) : ISystem
    {
        public int Priority => (int)priority;

        public void Update(IEntityDatabase database, float deltaTime)
        {
            foreach (var id in database.Query<Transform, CameraController, ActiveCamera, FreeCamera>())
            {
                ref var transform = ref database.GetComponent<Transform>(id);
                ref var controller = ref database.GetComponent<CameraController>(id);

                var mouseDelta = inputReader.GetMouseDelta();
                controller.CurrentYaw += mouseDelta.X * controller.Sensitivity;
                controller.CurrentPitch += mouseDelta.Y * controller.Sensitivity;

                float maxPitchRadians = controller.MaxPitch * MathUtils.DegToRad;
                controller.CurrentPitch = MathUtils.Clamp(controller.CurrentPitch, -maxPitchRadians, maxPitchRadians);
                transform.Rotation = Quaternion.CreateFromYawPitchRoll(controller.CurrentYaw, controller.CurrentPitch, 0f);

                var forward = transform.Rotation.Forward;
                var right = transform.Rotation.Right;

                if (forward.LengthSquared() > 0f) 
                    forward = forward.Normalized();

                if (right.LengthSquared() > 0f) 
                    right = right.Normalized();

                Vector3 moveDirection = inputReader.GetMovementDirection();

                if (moveDirection.LengthSquared() > 0f)
                {
                    var speed = controller.MoveSpeed;
                    if (inputReader.IsKeyDown(EngineKey.LeftShift))
                        speed *= controller.BoostMultiplier;

                    Vector3 finalMovement = (right * moveDirection.X) + (forward * moveDirection.Z) + (Vector3.Up * moveDirection.Y);

                    if (finalMovement.LengthSquared() > 0f)
                        finalMovement = finalMovement.Normalized();

                    transform.Position += finalMovement * speed * deltaTime;
                }
            }
        }
    }
}