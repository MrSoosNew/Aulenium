using Core.ECS.Components.Types;
using Core.ECS.Entities;
using Core.ECS.Systems;
using Math.Matrix;
using Math.Utilities;
using Math.Vectors;

namespace Engine.ECS.Systems
{
    public class CameraSystem : ISystem
    {
        private readonly uint priority;

        public int Priority => (int)priority;

        public CameraSystem(uint priority)
        {
            this.priority = priority;
        }

        public void Update(IEntityDatabase database, float deltaTime)
        {
            foreach (var (id, transform, camera, _) in database.Query<Transform, Camera, CameraState>())
            {
                ref var state = ref database.GetComponent<CameraState>(id);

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