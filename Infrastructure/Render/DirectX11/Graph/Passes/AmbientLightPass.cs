using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;
using Math.Matrix;
using Math.Vectors;
using System.Runtime.InteropServices;

namespace Infrastructure.Render.DirectX11.Graph.Passes
{
    public class AmbientLightPass : IGraphPass
    {
        [StructLayout(LayoutKind.Sequential, Pack = 16)]
        public struct AmbientLightConstants
        {
            public Matrix4x4 InverseViewProjection; // 64 байта
            public Vector3 CameraPosition;          // 12 байт
            public float LightIntensity;            // 4 байта
            public Vector3 LightPosition;           // 12 байт
            public float LightRange;                // 4 байта
            public Vector3 LightColor;              // 12 байт
            public float Padding;                   // 4 байта
        }

        public string Name => "AmbientLight";

        private TextureHandle albedoHandle;
        private TextureHandle normalHandle;
        private TextureHandle pbrHandle;
        private TextureHandle depthHandle;
        private TextureHandle mainTargetHandle;

        public void Setup(IGraphBuilder builder)
        {
            albedoHandle = builder.Read(builder.GetTransientTexture("Albedo"));
            normalHandle = builder.Read(builder.GetTransientTexture("Normal"));
            pbrHandle = builder.Read(builder.GetTransientTexture("PBR"));
            depthHandle = builder.ReadDepthTarget();

            mainTargetHandle = builder.WriteMainTarget();

            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var commands = frameStorage.GetQueue<AmbientLightCommand>().GetCommands();
            if (commands.IsEmpty)
                return;

            var renderer = context.Renderer;

            var camera = renderer.FrameContext.ActiveCamera;
            if (camera == null)
                return;

            var albedoTex = context.GetTexture(albedoHandle);
            var normalTex = context.GetTexture(normalHandle);
            var pbrTex = context.GetTexture(pbrHandle);
            var depthTex = context.GetTexture(depthHandle);
            var mainTarget = context.GetTexture(mainTargetHandle);

            renderer.SetRasterizerState(DefaultRenderState.CullNone);
            renderer.SetDepthStencilState(DefaultRenderState.DisabledDepth);
            renderer.SetBlendState(DefaultRenderState.AdditiveBlend);

            renderer.SetColorTargetOnly(mainTarget);
            renderer.SetViewport(0, 0, mainTarget.Width, mainTarget.Height);

            var inverseVP = camera.ViewProjectionMatrix.Inverse();
            var cameraPos = camera.WorldPosition;

            foreach (var command in commands)
            {
                var shader = command.Shader;

                var constants = GetAmbientLightConstants(inverseVP, cameraPos, command);

                shader.SetConstants(constants);
                shader.SetTexture(0, albedoTex);
                shader.SetTexture(1, normalTex);
                shader.SetTexture(2, pbrTex);
                shader.SetTexture(3, depthTex);
                shader.SetSampler(0, DefaultSamplerStates.AnisotropicWrap);

                renderer.Draw(command.VertexBuffer, shader);
            }
        }

        private static AmbientLightConstants GetAmbientLightConstants(Matrix4x4 inverseViewProjection, Vector3 cameraPosition, AmbientLightCommand command)
        {
            return new AmbientLightConstants
            {
                InverseViewProjection = inverseViewProjection,
                CameraPosition = cameraPosition,
                LightPosition = command.Light.Position,
                LightIntensity = command.Light.Intensity,
                LightColor = command.Light.Color.ToVector3(),
                LightRange = command.Light.Range,
            };
        }
    }
}