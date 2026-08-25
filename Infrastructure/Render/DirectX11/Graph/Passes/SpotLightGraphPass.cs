using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;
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
            public Matrix4x4 InverseViewProjection; // 64
            public Vector3 CameraPosition;          // 12
            public float LightIntensity;            // 4 
            public Vector3 LightPosition;           // 12
            public float LightRange;                // 4 
            public Vector3 LightColor;              // 12
            public float LightOuterCos;             // 4 
            public Vector3 LightDirection;          // 12
            public float LightInnerCos;             // 4
            public Matrix4x4 WorldToLightClip;      // 64
            public int ShadowAtlasIndex;            // 4
            public Vector3 Padding;                 // 12

        }

        public string Name => "SpotLight";

        private TextureHandle albedoHandle;
        private TextureHandle normalHandle;
        private TextureHandle pbrHandle;
        private TextureHandle depthHandle;
        private TextureHandle mainTargetHandle;
        private TextureHandle shadowAtlasHandle;

        public void Setup(IGraphBuilder builder)
        {
            albedoHandle = builder.Read(builder.GetTransientTexture("Albedo"));
            normalHandle = builder.Read(builder.GetTransientTexture("Normal"));
            pbrHandle = builder.Read(builder.GetTransientTexture("PBR"));
            depthHandle = builder.Read(builder.GetExternalTexture(RenderGraphResources.DepthTarget));
            mainTargetHandle = builder.Write(builder.GetExternalTexture(RenderGraphResources.MainTarget));

            shadowAtlasHandle = builder.Read(builder.GetTransientTexture("ShadowAtlasDepth"));

            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var commands = frameStorage.GetQueue<SpotLightCommand>().GetCommands();
            if (commands.IsEmpty) return;

            var renderer = context.Renderer;

            var albedoTex = context.GetTexture(albedoHandle);
            var normalTex = context.GetTexture(normalHandle);
            var pbrTex = context.GetTexture(pbrHandle);
            var depthTex = context.GetTexture(depthHandle);
            var mainTarget = context.GetTexture(mainTargetHandle);
            var shadowAtlasTex = context.GetTexture(shadowAtlasHandle);

            renderer.SetRasterizerState(DefaultRenderState.CullNone);
            renderer.SetDepthStencilState(DefaultRenderState.DisabledDepth);
            renderer.SetBlendState(DefaultRenderState.AdditiveBlend);

            renderer.SetColorTargetOnly(mainTarget);
            renderer.SetViewport(0, 0, renderer.FrameContext.Width, renderer.FrameContext.Height);

            var camera = renderer.FrameContext.ActiveCamera;
            var inverseVP = camera.ViewProjectionMatrix.Inverse();
            var cameraPos = camera.WorldPosition;

            foreach (var command in commands)
            {
                var shader = command.Shader;
                var constants = GetSpotLightConstants(inverseVP, cameraPos, command);

                shader.SetConstants(constants);

                shader.SetTexture(0, albedoTex);
                shader.SetTexture(1, normalTex);
                shader.SetTexture(2, pbrTex);
                shader.SetTexture(3, depthTex);
                shader.SetTexture(4, shadowAtlasTex);
                shader.SetSampler(0, DefaultSamplerStates.AnisotropicWrap);
                shader.SetSampler(1, DefaultSamplerStates.PointClamp);

                renderer.Draw(command.VertexBuffer, shader);
            }
        }

        private static SpotLightConstants GetSpotLightConstants(Matrix4x4 inverseViewProjection, Vector3 cameraPosition, SpotLightCommand command)
        {
            return new SpotLightConstants
            {
                InverseViewProjection = inverseViewProjection,
                CameraPosition = cameraPosition,
                LightPosition = command.Light.Position,
                LightIntensity = command.Light.Intensity,
                LightColor = command.Light.Color.ToVector3(),
                LightRange = command.Light.Range,
                LightDirection = command.Light.Direction,
                LightInnerCos = command.Light.InnerCos,
                LightOuterCos = command.Light.OuterCos,
                ShadowAtlasIndex = command.ShadowAtlasIndex,
                WorldToLightClip = command.WorldToLightClip
            };
        }
    }
}