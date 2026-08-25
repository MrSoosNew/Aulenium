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
    public class PointLightGraphPass : IGraphPass
    {
        [StructLayout(LayoutKind.Sequential, Pack = 16)]
        public struct PointLightConstants
        {
            public Matrix4x4 InverseViewProjection;
            public Vector3 CameraPosition;
            public float LightIntensity;
            public Vector3 LightPosition;
            public float LightRange;
            public Vector3 LightColor;
            public int ShadowAtlasIndex;
        }

        public string Name => "PointLight";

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
            shadowAtlasHandle = builder.Read(builder.GetTransientTexture("PointShadowAtlas"));

            mainTargetHandle = builder.Write(builder.GetExternalTexture(RenderGraphResources.MainTarget));

            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var commands = frameStorage.GetQueue<PointLightCommand>().GetCommands();
            if (commands.IsEmpty)
                return;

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
            renderer.SetViewport(0, 0, mainTarget.Width, mainTarget.Height);

            var camera = renderer.FrameContext.ActiveCamera;
            var inverseVP = camera.ViewProjectionMatrix.Inverse();
            var cameraPos = camera.WorldPosition;

            foreach (var command in commands)
            {
                var shader = command.Shader;
                var constants = GetPointLightConstants(inverseVP, cameraPos, command);

                shader.SetConstants(constants);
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

        private static PointLightConstants GetPointLightConstants(Matrix4x4 inverseViewProjection, Vector3 cameraPosition, PointLightCommand command)
        {
            return new PointLightConstants
            {
                InverseViewProjection = inverseViewProjection,
                CameraPosition = cameraPosition,
                LightPosition = command.Light.Position,
                LightIntensity = command.Light.Intensity,
                LightColor = command.Light.Color.ToVector3(),
                LightRange = command.Light.Range,
                ShadowAtlasIndex = command.ShadowAtlasIndex
            };
        }
    }
}