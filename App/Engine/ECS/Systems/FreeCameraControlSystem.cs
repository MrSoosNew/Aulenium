using App.Engine.ECS.Components;
using App.Engine.Input;
using Core.ECS.Components.Types;
using Core.ECS.Entities;
using Core.ECS.Systems;
using Math.Quaternions;
using Math.Utilities;
using Math.Vectors;

namespace App.Engine.ECS.Systems
{
    public class FreeCameraControlSystem : ISystem
    {
        private readonly uint priority;
        private readonly IInputReader inputReader;

        public int Priority => (int)priority;

        public FreeCameraControlSystem(IInputReader inputReader, uint priority)
        {
            this.priority = priority;
            this.inputReader = inputReader;
        }

        public void Update(IEntityDatabase database, float deltaTime)
        {
            foreach (var (id, _, _, _, _) in database.Query<Transform, CameraController, ActiveCamera, FreeCamera>())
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

                if (forward.LengthSquared() > 0f) forward = forward.Normalized();
                if (right.LengthSquared() > 0f) right = right.Normalized();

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