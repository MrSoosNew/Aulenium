using System.Runtime.InteropServices;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States;
using Engine.Events;
using Engine.Render.Graph;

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
            albedoHandle = builder.Read(builder.CreateTransientTexture(RenderGraphResources.GBufferAlbedo, default));
            normalHandle = builder.Read(builder.CreateTransientTexture(RenderGraphResources.GBufferNormal, default));
            pbrHandle = builder.Read(builder.CreateTransientTexture(RenderGraphResources.GBufferPBR, default));
            depthHandle = builder.Read(builder.ImportExternalTexture(RenderGraphResources.DepthTarget, default));

            mainTargetHandle = builder.Write(builder.ImportExternalTexture(RenderGraphResources.MainTarget, default));
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var effectCommands = frameStorage.DebugCommands;
            if (effectCommands.Count == 0)
                return;

            var renderer = context.Renderer;

            var albedoTex = context.GetTexture(albedoHandle);
            var normalTex = context.GetTexture(normalHandle);
            var pbrTex = context.GetTexture(pbrHandle);
            var depthTex = context.GetTexture(depthHandle);
            var mainTarget = context.GetTexture(mainTargetHandle);

            renderer.SetRasterizerState(DefaultState.CullNone);
            renderer.SetRenderTarget(mainTarget, null);
            renderer.SetViewport(0, 0, mainTarget.Width, mainTarget.Height);

            foreach (var command in effectCommands)
            {
                if (command.Material?.ShaderProgram == null || command.VertexBuffer == null)
                {
                    SystemEventService.Instance.Warning("Пропуск: Material, ShaderProgram или VertexBuffer равен null", EventCategory.Rendering, "DebugPass.Execute");
                    continue;
                }

                var shader = command.Material.ShaderProgram;

                var constants = new DebugConstants
                {
                    DebugMode = MapDebugMode(command.Mode),
                    NearPlane = command.NearPlane,
                    FarPlane = command.FarPlane,
                    Padding = 0
                };

                shader.ResetBufferWriter();
                shader.SetConstants(constants);

                shader.SetTexture("GBufferAlbedo", albedoTex);
                shader.SetTexture("GBufferNormal", normalTex);
                shader.SetTexture("GBufferPBR", pbrTex);
                shader.SetTexture("DepthBuffer", depthTex);

                renderer.Draw(command.VertexBuffer, shader, command.Material);
            }

            renderer.ResetRasterizerState();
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