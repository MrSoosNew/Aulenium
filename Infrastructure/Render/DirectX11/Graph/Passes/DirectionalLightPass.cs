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
    public class DirectionalLightPass : IGraphPass
    {
        [StructLayout(LayoutKind.Sequential, Pack = 16)]
        public struct DirectionalLightConstants
        {
            public Matrix4x4 InverseViewProjection;      // 64
            public Matrix4x4 ViewMatrix;                 // 64
            public Matrix4x4 Cascade0;                   // 64
            public Matrix4x4 Cascade1;                   // 64
            public Matrix4x4 Cascade2;                   // 64
            public Matrix4x4 Cascade3;                   // 64
            public Vector3 CameraPosition;               // 12
            public float LightIntensity;                 // 4
            public Vector3 LightDirection;               // 12
            public float LightRange;                     // 4
            public Vector3 LightColor;                   // 12
            public int ShadowAtlasIndex;                 // 4
            public Vector4 CascadeSplitDepths;           // 16
            public Vector3 LightPosition;                // 12
            public float Pudding;                        // 4
        }

        public string Name => "DirectionalLight";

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
            shadowAtlasHandle = builder.Read(builder.GetTransientTexture("DirectionalShadowAtlas"));
            depthHandle = builder.ReadDepthTarget();

            mainTargetHandle = builder.WriteMainTarget();

            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var commands = frameStorage.GetQueue<DirectionalLightCommand>().GetCommands();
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
            var shadowAtlasTex = context.GetTexture(shadowAtlasHandle);

            renderer.SetRasterizerState(DefaultRenderState.CullNone);
            renderer.SetDepthStencilState(DefaultRenderState.DisabledDepth);
            renderer.SetBlendState(DefaultRenderState.AdditiveBlend);

            renderer.SetColorTargetOnly(mainTarget);
            renderer.SetViewport(0, 0, mainTarget.Width, mainTarget.Height);

            var inverseVP = camera.ViewProjectionMatrix.Inverse();
            var cameraPos = camera.WorldPosition;
            var viewMatrix = camera.ViewMatrix;

            foreach (var command in commands)
            {
                var shader = command.Shader;

                shader.SetConstants(GetDirectionalLightConstants(inverseVP, cameraPos, viewMatrix, command));
                shader.SetTexture(0, albedoTex);
                shader.SetTexture(1, normalTex);
                shader.SetTexture(2, pbrTex);
                shader.SetTexture(3, depthTex);
                shader.SetTexture(4, shadowAtlasTex);
                shader.SetSampler(0, DefaultSamplerStates.AnisotropicWrap);
                shader.SetSampler(1, DefaultSamplerStates.ShadowPCF2x2);

                renderer.Draw(command.VertexBuffer, shader);
            }
        }

        private static DirectionalLightConstants GetDirectionalLightConstants(
            Matrix4x4 inverseViewProjection, Vector3 cameraPosition, 
            Matrix4x4 viewMatrix, DirectionalLightCommand command)
        {
            var vps = command.CascadeViewProjections;

            return new DirectionalLightConstants
            {
                InverseViewProjection = inverseViewProjection,
                ViewMatrix = viewMatrix,
                CameraPosition = cameraPosition,
                LightIntensity = command.Light.Intensity,
                LightDirection = command.Light.Direction,
                LightPosition = command.Light.Position,
                LightRange = command.Light.Range,
                LightColor = command.Light.Color.ToVector3(),
                ShadowAtlasIndex = vps != null ? 0 : -1,
                CascadeSplitDepths = command.CascadeSplitDepths,
                Cascade0 = vps?[0] ?? Matrix4x4.Identity,
                Cascade1 = vps?[1] ?? Matrix4x4.Identity,
                Cascade2 = vps?[2] ?? Matrix4x4.Identity,
                Cascade3 = vps?[3] ?? Matrix4x4.Identity,
            };
        }
    }
}