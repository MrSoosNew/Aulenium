using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States;
using Core.Resources.Data.Textures;
using Engine.Events;
using Engine.Render.Graph;
using Math.Color;
using Math.Matrix;
using Math.Vectors;
using System.Runtime.InteropServices;

namespace Infrastructure.Render.DirectX11.Graph.Passes
{
    public class GeometryGraphPass : IGraphPass
    {
        [StructLayout(LayoutKind.Sequential, Pack = 16)]
        public struct GeometryShaderConstants
        {
            public Matrix4x4 World;               // 64 байта

            public Matrix4x4 WorldViewProjection; // 64 байта

            public Vector4 AlbedoColor;           // 16 байт

            public float Metallic;                // 4 байта
            public float Roughness;               // 4 байта
            public float Emission;                // 4 байта
            public float Padding;                 // 4 байта
        }

        public string Name => "Geometry";

        private TextureHandle albedoHandle;
        private TextureHandle normalHandle;
        private TextureHandle pbrHandle;
        private TextureHandle depthHandle;

        private readonly ITarget[] gBuffers = new ITarget[3];

        public void Setup(IGraphBuilder builder)
        {
            var albedoDesc = TargetDescription.GetFullSize(TextureFormat.Rgba32, false);
            var normalDesc = TargetDescription.GetFullSize(TextureFormat.Rgba16_Float, false);
            var pbrDesc = TargetDescription.GetFullSize(TextureFormat.Rgba32, false);

            albedoHandle = builder.Write(builder.CreateTransientTarget(RenderGraphResources.GBufferAlbedo, albedoDesc));
            normalHandle = builder.Write(builder.CreateTransientTarget(RenderGraphResources.GBufferNormal, normalDesc));
            pbrHandle = builder.Write(builder.CreateTransientTarget(RenderGraphResources.GBufferPBR, pbrDesc));

            depthHandle = builder.Write(builder.ImportExternalTarget(RenderGraphResources.DepthTarget, null));
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var geometryCommands = frameStorage.GeometryCommands;
            if (geometryCommands.Count == 0)
                return;

            var renderer = context.Renderer;

            gBuffers[0] = context.GetTarget(albedoHandle);
            gBuffers[1] = context.GetTarget(normalHandle);
            gBuffers[2] = context.GetTarget(pbrHandle);
            var depthTarget = context.GetTarget(depthHandle);

            renderer.ClearRenderTarget(gBuffers[0], ColorHDR.Black);
            renderer.ClearRenderTarget(gBuffers[1], new ColorHDR(0.5f, 0.5f, 1.0f, 1.0f));
            renderer.ClearRenderTarget(gBuffers[2], ColorHDR.Black);
            renderer.ClearDepthBuffer(depthTarget, 1.0f);

            renderer.SetDepthStencilState(DefaultState.OpaqueDepth);
            renderer.SetRenderTargets(gBuffers, depthTarget);

            var camera = renderer.FrameContext.ActiveCamera;

            foreach (var command in geometryCommands)
            {
                if (command.Material?.ShaderProgram == null)
                {
                    SystemEventService.Instance.Warning("Пропуск команды: Material или ShaderProgram null", EventCategory.Rendering, "GeometryPass.Execute");
                    continue;
                }

                var shader = command.Material.ShaderProgram;
                var constants = GetGeometryConstants(command, camera);

                shader.ResetBufferWriter();
                shader.SetConstants(constants);

                renderer.DrawIndexed(command.VertexBuffer, command.IndexBuffer, shader, command.Material);
            }

            renderer.ResetDepthStencilState();
        }

        private static GeometryShaderConstants GetGeometryConstants(GeometryCommand command, IFrameCamera camera)
        {
            return new GeometryShaderConstants
            {
                World = command.WorldMatrix,
                WorldViewProjection = command.WorldMatrix * camera.ViewProjectionMatrix,
                AlbedoColor = command.Material.AlbedoColor.ToVector4(),
                Metallic = command.Material.Metallic,
                Roughness = command.Material.Roughness,
                Emission = command.Material.Emission
            };
        }
    }
}
