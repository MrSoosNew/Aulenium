using App.WorldEditor.ECS.Components;
using App.WorldEditor.Inputs;
using Core.Content.ECS.Components;
using Core.ECS;
using Core.Math.Quaternions;
using Core.Math.Utilities;
using Core.Math.Vectors;

namespace App.WorldEditor.ECS.Systems
{
    public class FirstPersonCameraControlSystem(IInputReader inputReader, uint priority) : ISystem
    {
        public int Priority => (int)priority;

        public void Update(IEntityDatabase database, float deltaTime)
        {
            var entities = database.Query<Transform, ActiveCamera, FirstPersonCameraController>();

            foreach (var id in entities)
            {
                if (!database.HasComponent<FirstPersonCameraState>(id))
                    database.AddComponent(id, new FirstPersonCameraState(0f, 0f));

                ref var transform = ref database.GetComponent<Transform>(id);
                ref var settings = ref database.GetComponent<FirstPersonCameraController>(id);
                ref var state = ref database.GetComponent<FirstPersonCameraState>(id);

                var mouseDelta = inputReader.GetMouseDelta();
                state.Yaw += mouseDelta.X * settings.Sensitivity;
                state.Pitch += mouseDelta.Y * settings.Sensitivity;

                float maxPitchRadians = MathUtils.DegreesToRadians(settings.MaxPitch);
                state.Pitch = MathUtils.Clamp(state.Pitch, -maxPitchRadians, maxPitchRadians);

                transform.Rotation = Quaternion.CreateFromYawPitchRoll(state.Yaw, state.Pitch, 0f);

                var forward = transform.Rotation.Forward;
                var right = transform.Rotation.Right;

                if (forward.LengthSquared() > 0f)
                    forward = forward.Normalized();

                if (right.LengthSquared() > 0f)
                    right = right.Normalized();

                var moveDirection = GetMoveDirection(forward, right);

                var speed = settings.MoveSpeed;
                if (inputReader.IsKeyDown(EngineKey.LeftShift))
                    speed *= settings.BoostMultiplier;

                transform.Position += moveDirection * speed * deltaTime;
            }
        }

        private Vector3 GetMoveDirection(Vector3 forward, Vector3 right)
        {
            var moveDirection = Vector3.Zero;

            if (inputReader.IsKeyDown(EngineKey.W))
                moveDirection += forward;

            if (inputReader.IsKeyDown(EngineKey.S))
                moveDirection -= forward;

            if (inputReader.IsKeyDown(EngineKey.D))
                moveDirection += right;

            if (inputReader.IsKeyDown(EngineKey.A))
                moveDirection -= right;

            if (inputReader.IsKeyDown(EngineKey.Space))
                moveDirection += Vector3.Up;

            if (inputReader.IsKeyDown(EngineKey.LeftControl))
                moveDirection -= Vector3.Up;

            return moveDirection.LengthSquared() > 0f ? moveDirection.Normalized() : Vector3.Zero;
        }
    }
}