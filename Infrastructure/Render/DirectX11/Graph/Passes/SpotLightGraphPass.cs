using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States;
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
            albedoHandle = builder.Read(builder.CreateTransientTexture(RenderGraphResources.GBufferAlbedo, default));
            normalHandle = builder.Read(builder.CreateTransientTexture(RenderGraphResources.GBufferNormal, default));
            pbrHandle = builder.Read(builder.CreateTransientTexture(RenderGraphResources.GBufferPBR, default));
            depthHandle = builder.Read(builder.ImportExternalTexture(RenderGraphResources.DepthTarget, default));

            mainTargetHandle = builder.Write(builder.ImportExternalTexture(RenderGraphResources.MainTarget, default));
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

            renderer.SetRasterizerState(DefaultState.CullNone);
            renderer.SetDepthStencilState(DefaultState.DisabledDepth);
            renderer.SetBlendState(DefaultState.AdditiveBlend);

            renderer.SetRenderTarget(mainTarget, null);
            renderer.SetViewport(0, 0, mainTarget.Width, mainTarget.Height);

            var camera = renderer.FrameContext.ActiveCamera;
            var inverseVP = camera.ViewProjectionMatrix.Inverse();
            var cameraPos = camera.WorldPosition;

            foreach (var command in lightCommands)
            {
                if (command.Material?.ShaderProgram == null || command.VertexBuffer == null)
                    continue;

                var shader = command.Material.ShaderProgram;

                shader.ResetBufferWriter();
                shader.SetConstants(GetSpotLightConstants(inverseVP, cameraPos, command.Light));

                shader.SetTexture("GBufferAlbedo", albedoTex);
                shader.SetTexture("GBufferNormal", normalTex);
                shader.SetTexture("GBufferPBR", pbrTex);
                shader.SetTexture("DepthBuffer", depthTex);

                renderer.Draw(command.VertexBuffer, shader, command.Material);
            }

            renderer.ResetRasterizerState();
            renderer.ResetDepthStencilState();
            renderer.ResetBlendState();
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