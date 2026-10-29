using App.WorldEditor.ECS.Components;
using App.WorldEditor.Inputs;
using Core.Content.ECS.Components;
using Core.ECS;
using Core.Math.Quaternions;
using Core.Math.Utilities;
using Core.Math.Vectors;

namespace App.WorldEditor.ECS.Systems
{
    public class OrbitCameraControlSystem(IInputReader inputReader, uint priority) : ISystem
    {
        public int Priority => (int)priority;

        public void Update(IEntityDatabase database, float deltaTime)
        {
            var entities = database.Query<Transform, ActiveCamera, OrbitCameraController>();

            foreach (var id in entities)
            {
                if (!database.HasComponent<OrbitCameraState>(id))
                    database.AddComponent(id, new OrbitCameraState(Vector3.Zero, 0f, 0f, 0f));

                ref var transform = ref database.GetComponent<Transform>(id);
                ref var settings = ref database.GetComponent<OrbitCameraController>(id);
                ref var state = ref database.GetComponent<OrbitCameraState>(id);

                var mouseDelta = inputReader.GetMouseDelta();

                if (inputReader.IsKeyDown(EngineKey.RMB))
                {
                    state.Yaw += mouseDelta.X * settings.Sensitivity;
                    state.Pitch += mouseDelta.Y * settings.Sensitivity;

                    float maxPitchRadians = MathUtils.DegreesToRadians(settings.MaxPitch);
                    state.Pitch = MathUtils.Clamp(state.Pitch, -maxPitchRadians, maxPitchRadians);
                }

                if (inputReader.IsKeyDown(EngineKey.CMB))
                {
                    var rotation = Quaternion.CreateFromYawPitchRoll(state.Yaw, state.Pitch, 0f);
                    var right = rotation.Right;
                    var up = rotation.Up;

                    var panOffset = (right * -mouseDelta.X + up * mouseDelta.Y) * settings.PanSpeed * state.Distance;
                    state.Target += panOffset;
                }

                var scroll = inputReader.GetScrollDelta();
                if (scroll != 0)
                {
                    state.Distance -= scroll * settings.ZoomSpeed * state.Distance;
                    state.Distance = MathUtils.Clamp(state.Distance, settings.MinDistance, settings.MaxDistance);
                }

                var rotation2 = Quaternion.CreateFromYawPitchRoll(state.Yaw, state.Pitch, 0f);
                var offset = rotation2.Backward * state.Distance;

                transform.Position = state.Target + offset;
                transform.Rotation = rotation2;
            }
        }
    }
}