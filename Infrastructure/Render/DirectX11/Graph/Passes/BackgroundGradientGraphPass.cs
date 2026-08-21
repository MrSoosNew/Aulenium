using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States.RenderStates;
using Engine.Render.Graph;
using Math.Matrix;
using Math.Vectors;
using System.Runtime.InteropServices;
using static Infrastructure.Render.DirectX11.Graph.Passes.BackgroundPanoramaGraphPass;

namespace Infrastructure.Render.DirectX11.Graph.Passes
{
    public class BackgroundGradientGraphPass : IGraphPass
    {
        [StructLayout(LayoutKind.Sequential, Pack = 16)]
        public struct GradientShaderConstants
        {
            public Matrix4x4 InverseViewProjection; // 64 байта
            public Vector4 TopColor;                // 16 байт
            public Vector4 BottomColor;             // 16 байт
            public Vector3 Position;                // 12 байт
            public float Range;                     // 4 байта
            public float Smoothness;                // 4 байта
            public float Offset;                    // 4 байта
            public Vector2 Padding;                 // 8 байт
        }

        public string Name => "BackgroundGradient";

        private TextureHandle depthHandle;
        private TextureHandle mainTargetHandle;

        public void Setup(IGraphBuilder builder)
        {
            depthHandle = builder.Read(builder.GetExternalTexture(RenderGraphResources.DepthTarget));

            mainTargetHandle = builder.Write(builder.GetExternalTexture(RenderGraphResources.MainTarget));

            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var commands = frameStorage.GetQueue<BackgroundGradientCommand>().GetCommands();
            if (commands.IsEmpty)
                return;

            var renderer = context.Renderer;
            var depthTarget = context.GetTexture(depthHandle);
            var mainTarget = context.GetTexture(mainTargetHandle);

            renderer.SetRasterizerState(DefaultRenderState.CullNone);
            renderer.SetDepthStencilState(DefaultRenderState.DepthReadLessEqual);

            renderer.SetColorAndDepthTarget(mainTarget, depthTarget);
            renderer.SetViewport(0, 0, mainTarget.Width, mainTarget.Height);

            var camera = renderer.FrameContext.ActiveCamera;

            var viewWithoutTranslation = GetViewWithoutTranslation(camera.ViewMatrix);

            var invVP = (viewWithoutTranslation * camera.ProjectionMatrix).Inverse();

            foreach (var command in commands)
            {
                var shader = command.Shader;

                var constants = GetGradientShaderConstants(invVP, command);

                shader.SetConstants(constants);

                renderer.Draw(command.VertexBuffer, shader);
            }
        }

        private static GradientShaderConstants GetGradientShaderConstants(Matrix4x4 invVP, BackgroundGradientCommand command)
        {
            return new GradientShaderConstants
            {
                InverseViewProjection = invVP,
                TopColor = command.Data.TopColor.ToVector4(),
                BottomColor = command.Data.BottomColor.ToVector4(),
                Position = command.Data.Position,
                Range = command.Data.Range,
                Smoothness = command.Data.Smoothness,
                Offset = command.Data.Offset
            };
        }

        private static Matrix4x4 GetViewWithoutTranslation(Matrix4x4 viewMatrix)
        {
            return new Matrix4x4(
                viewMatrix.M11, viewMatrix.M12, viewMatrix.M13, viewMatrix.M14,
                viewMatrix.M21, viewMatrix.M22, viewMatrix.M23, viewMatrix.M24,
                viewMatrix.M31, viewMatrix.M32, viewMatrix.M33, viewMatrix.M34,
                0, 0, 0, viewMatrix.M44);
        }
    }
}