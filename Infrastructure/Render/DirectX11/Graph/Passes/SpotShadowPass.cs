using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States.RenderStates;
using Core.Resources.Data.Lights;
using Core.Resources.Data.Textures;
using Infrastructure.Render.DirectX11.Data.Textures;
using Math.Matrix;
using Math.Utilities;
using Math.Vectors;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Infrastructure.Render.DirectX11.Graph.Passes
{
    public class SpotShadowPass : IGraphPass
    {
        public string Name => "SpotShadow";
        private TextureHandle atlasDepthHandle;

        [StructLayout(LayoutKind.Sequential, Pack = 16)]
        public struct ShadowConstants
        {
            public Matrix4x4 WorldViewProjection;
        }

        private const int MaxLights = 32;
        private const int Resolution = 1024;

        public void Setup(IGraphBuilder builder)
        {
            var bindFlags = TextureBindFlags.DepthStencil | TextureBindFlags.ShaderResource;
            var desc = TextureDescription.Absolute(
                Resolution, Resolution, MaxLights,
                TextureClearValue.DepthTarget(1.0f),
                TextureFormat.Depth32Float, bindFlags,
                TextureDimension.Texture2DArray, 1);

            atlasDepthHandle = builder.Write(builder.CreateTransientTexture("ShadowAtlasDepth", desc));
            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var lightQueue = frameStorage.GetQueue<SpotLightCommand>();
            var lightCommands = lightQueue.GetCommands();
            var casterCommands = frameStorage.GetQueue<ShadowCasterCommand>().GetCommands();

            if (lightCommands.IsEmpty || casterCommands.IsEmpty) return;

            var renderer = context.Renderer;
            var atlasTarget = (D3D11Texture)context.GetTexture(atlasDepthHandle);

            renderer.SetDepthStencilState(DefaultRenderState.OpaqueDepth);
            renderer.SetViewport(0, 0, Resolution, Resolution);

            int currentSlot = 0;

            for (int i = 0; i < lightCommands.Length; i++)
            {
                var cmd = lightCommands[i];

                if (currentSlot >= MaxLights)
                {
                    lightQueue[i] = new SpotLightCommand(cmd.VertexBuffer, cmd.Shader, cmd.Light, -1, cmd.WorldToLightClip);
                    continue;
                }

                var lightVP = CalculateLightViewProjection(cmd.Light);

                lightQueue[i] = new SpotLightCommand(cmd.VertexBuffer, cmd.Shader, cmd.Light, currentSlot, lightVP);

                renderer.SetDepthTargetSliceOnly(atlasTarget, currentSlot);
                renderer.ClearDepthTargetSlice(atlasTarget, currentSlot);

                foreach (var caster in casterCommands)
                {
                    var constants = GetShadowConstants(caster, lightVP);

                    caster.Shader.SetConstants(constants);
                    renderer.DrawIndexed(caster.Mesh.VertexBuffer, caster.Mesh.IndexBuffer, caster.Shader, caster.Mesh.PrimitiveTopology);
                }

                currentSlot++;
            }

            renderer.SetViewport(0, 0, renderer.FrameContext.Width, renderer.FrameContext.Height);
        }

        private static Matrix4x4 CalculateLightViewProjection(SpotLightData light)
        {
            float fovRadians = MathUtils.DegToRad * light.OuterAngle * 2.0f;

            var view = Matrix4x4.CreateLookAt(light.Position, light.Position + light.Direction, Vector3.Up);
            var proj = Matrix4x4.CreatePerspective(fovRadians, 1.0f, 0.1f, light.Range);

            return view * proj;
        }

        private static ShadowConstants GetShadowConstants(ShadowCasterCommand casterCommand, Matrix4x4 lightVP)
        {
            return new ShadowConstants
            {
                WorldViewProjection = casterCommand.WorldMatrix * lightVP
            };
        }
    }
}