using Core.ECS.Components;
using Core.ECS.Entities;
using Core.ECS.Systems;
using Core.Math.Matrix;
using Core.Math.Utilities;
using Core.Math.Vectors;

namespace Engine.ECS.Systems
{
    public class CameraSystem(uint priority) : ISystem
    {
        public int Priority => (int)priority;

        public void Update(IEntityDatabase database, float deltaTime)
        {
            foreach (var id in database.Query<Transform, Camera>())
            {
                if (!database.HasComponent<CameraState>(id))
                {
                    ref var initialTransform = ref database.GetComponent<Transform>(id);
                    database.AddComponent(id, new CameraState(
                        initialTransform.Position,
                        Matrix4x4.Identity,
                        Matrix4x4.Identity,
                        Matrix4x4.Identity));
                }

                ref var state = ref database.GetComponent<CameraState>(id);
                ref var transform = ref database.GetComponent<Transform>(id);
                ref var camera = ref database.GetComponent<Camera>(id);

                state.WorldPosition = transform.Position;

                var forward = transform.Rotation.Forward;
                var target = transform.Position + forward;

                state.ViewMatrix = Matrix4x4.CreateLookAt(
                    state.WorldPosition,
                    target,
                    Vector3.Up);

                state.ProjectionMatrix = Matrix4x4.CreatePerspective(
                    camera.Fov * MathUtils.DegToRad,
                    1f,
                    camera.NearPlane,
                    camera.FarPlane);

                state.ViewProjectionMatrix = state.ViewMatrix * state.ProjectionMatrix;
            }
        }
    }
}