using Core.Content.ECS.Components;
using Core.ECS;
using Core.Math.Matrix;
using Core.Math.Vectors;
using Core.Render;
using Core.Render.Frame;
using Core.Resource;

namespace Engine.Render.Frame.CommandCollectors;

public class CameraCollector : IFrameCommandCollector
{
    public void Collect(
        IRender renderer,
        IEntityDatabase database,
        IRenderDataCache renderDataService,
        IResourceRegistry resourceService,
        FrameStorage frameStorage)
    {
        var target = renderer.CurrentTarget ?? renderer.MainTarget;
        if (target == null)
            return;

        int width = target.Width;
        int height = target.Height;

        if (width == 0 || height == 0)
            return;

        float aspect = (float)width / height;

        var queue = frameStorage.GetQueue<CameraCommand>();

        foreach (var id in database.Query<ActiveCamera, Camera, CameraState>())
        {
            var camera = database.GetComponent<Camera>(id);
            var state = database.GetComponent<CameraState>(id);

            float aspectCorrection = 1.0f / aspect;
            var scaleMatrix = Matrix4x4.CreateScale(new Vector3(aspectCorrection, 1.0f, 1.0f));

            var viewMatrix = state.ViewMatrix;
            var projectionMatrix = state.ProjectionMatrix * scaleMatrix;

            queue.Add(new CameraCommand(
                viewMatrix,
                projectionMatrix,
                state.WorldPosition,
                camera.NearPlane,
                camera.FarPlane));

            break;
        }
    }
}