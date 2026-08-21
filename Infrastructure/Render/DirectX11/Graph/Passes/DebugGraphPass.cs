using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;
using Core.Resources.Data.Lights;
using Engine.Render.Graph;
using System.Runtime.InteropServices;
using static Infrastructure.Render.DirectX11.Graph.Passes.DirectionalLightGraphPass;

namespace Infrastructure.Render.DirectX11.Graph.Passes
{
    public class DebugGraphPass : IGraphPass
    {
        [StructLayout(LayoutKind.Sequential, Pack = 16)]
        public struct DebugConstants
        {
            public int DebugMode;
            public float NearPlane;
            public float FarPlane;
            public float Padding;
        }

        public string Name => "Debug";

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
            var commands = frameStorage.GetQueue<DebugCommand>().GetCommands();
            if (commands.IsEmpty)
                return;

            var renderer = context.Renderer;

            var albedoTex = context.GetTexture(albedoHandle);
            var normalTex = context.GetTexture(normalHandle);
            var pbrTex = context.GetTexture(pbrHandle);
            var depthTex = context.GetTexture(depthHandle);
            var mainTarget = context.GetTexture(mainTargetHandle);

            renderer.SetRasterizerState(DefaultRenderState.CullNone);
            renderer.SetColorTargetOnly(mainTarget);
            renderer.SetViewport(0, 0, mainTarget.Width, mainTarget.Height);

            foreach (var command in commands)
            {
                var shader = command.Shader;

                var constants = GetDebugConstants(command);

                shader.SetConstants(constants);
                shader.SetTexture(0, albedoTex);
                shader.SetTexture(1, normalTex);
                shader.SetTexture(2, pbrTex);
                shader.SetTexture(3, depthTex);
                shader.SetSampler(0, DefaultSamplerStates.AnisotropicWrap);

                renderer.Draw(command.VertexBuffer, shader);
            }
        }

        private static DebugConstants GetDebugConstants(DebugCommand command)
        {
            return new DebugConstants
            {
                DebugMode = MapDebugMode(command.Mode),
                NearPlane = command.NearPlane,
                FarPlane = command.FarPlane,
                Padding = 0
            };
        }

        private static int MapDebugMode(DebugMode mode)
        {
            return mode switch
            {
                DebugMode.Texture => 0,
                DebugMode.Normal => 1,
                DebugMode.PBR => 2,
                DebugMode.Depth => 3,
                DebugMode.UV => 4,
                _ => 0
            };
        }
    }
}