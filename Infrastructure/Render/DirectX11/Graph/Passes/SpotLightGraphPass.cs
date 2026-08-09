using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;
using Core.Resources.Data.Lights;
using Engine.Render.Graph;
using Math.Matrix;
using Math.Vectors;
using System.Runtime.InteropServices;

namespace Infrastructure.Render.DirectX11.Graph.Passes
{
    public class SpotLightGraphPass : IGraphPass
    {
        [StructLayout(LayoutKind.Sequential, Pack = 16)]
        public struct SpotLightConstants
        {
            public Matrix4x4 InverseViewProjection; // 64 байта
            public Vector3 CameraPosition;          // 12 байт
            public float LightIntensity;            // 4 байта
            public Vector3 LightPosition;           // 12 байт
            public float LightRange;                // 4 байта
            public Vector3 LightColor;              // 12 байт
            public float LightOuterCos;             // 4 байта
            public Vector3 LightDirection;          // 12 байт
            public float LightInnerCos;             // 4 байта
        }

        public string Name => "SpotLight";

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
            depthHandle = builder.Read(builder.GetExternalTexture(RenderGraphResources.DepthTarget));

            mainTargetHandle = builder.Write(builder.GetExternalTexture(RenderGraphResources.MainTarget));

            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var lightCommands = frameStorage.SpotLightCommands;
            if (lightCommands.Count == 0)
                return;

            var renderer = context.Renderer;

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

            var camera = renderer.FrameContext.ActiveCamera;
            var inverseVP = camera.ViewProjectionMatrix.Inverse();
            var cameraPos = camera.WorldPosition;

            foreach (var command in lightCommands)
            {
                if (command.Material?.ShaderProgram == null || command.VertexBuffer == null)
                    continue;

                var shader = command.Material.ShaderProgram;

                shader.SetConstants(GetSpotLightConstants(inverseVP, cameraPos, command.Light));

                shader.SetTexture(0, albedoTex);
                shader.SetTexture(1, normalTex);
                shader.SetTexture(2, pbrTex);
                shader.SetTexture(3, depthTex);

                shader.SetSampler(0, DefaultSamplerStates.AnisotropicWrap);

                renderer.Draw(command.VertexBuffer, shader, command.Material);
            }
        }

        private static SpotLightConstants GetSpotLightConstants(Matrix4x4 inverseViewProjection, Vector3 cameraPosition, SpotLightData data)
        {
            return new SpotLightConstants
            {
                InverseViewProjection = inverseViewProjection,
                CameraPosition = cameraPosition,
                LightPosition = data.Position,
                LightIntensity = data.Intensity,
                LightColor = data.Color.ToVector3(),
                LightRange = data.Range,
                LightDirection = data.Direction,
                LightInnerCos = data.InnerCos,
                LightOuterCos = data.OuterCos
            };
        }
    }
}