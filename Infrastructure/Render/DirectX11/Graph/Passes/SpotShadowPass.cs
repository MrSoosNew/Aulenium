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

        private const int MaxLights = 16;
        private const int Resolution = 4096;

        public void Setup(IGraphBuilder builder)
        {
            var sizeDescription = TextureSize.Absolute(Resolution, Resolution);
            var bindFlags = TextureBindFlags.DepthStencil | TextureBindFlags.ShaderResource;

            var desc = new TextureDescription(
                sizeDescription, MaxLights, 1,
                TextureClear.None,
                TextureFormat.Depth24Stencil8,
                TextureDimension.Texture2DArray,
                bindFlags, 1);

            atlasDepthHandle = builder.Write(builder.CreateTransientTexture("ShadowAtlasDepth", desc));
            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var lightQueue = frameStorage.GetQueue<SpotLightCommand>();
            var lightCommands = lightQueue.GetCommands();
            var casterCommands = frameStorage.GetQueue<ShadowCasterCommand>().GetCommands();

            if (lightCommands.IsEmpty || casterCommands.IsEmpty) 
                return;

            var renderer = context.Renderer;

            var camera = renderer.FrameContext.ActiveCamera;
            if (camera == null)
                return;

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
                renderer.ClearDepthTargetSlice(atlasTarget, currentSlot, 1);

                foreach (var caster in casterCommands)
                {
                    var shader = caster.Shader;
                    var mesh = caster.Mesh;
                    var constants = GetShadowConstants(caster, lightVP);

                    shader.SetConstants(constants);

                    renderer.DrawIndexed(mesh.VertexBuffer, mesh.IndexBuffer, shader, mesh.PrimitiveTopology);
                }

                currentSlot++;
            }

            renderer.SetViewport(0, 0, renderer.FrameContext.Width, renderer.FrameContext.Height);
        }

        private static Matrix4x4 CalculateLightViewProjection(SpotLightData light)
        {
            float fovRadians = MathUtils.DegToRad * light.OuterAngle * 2;

            var eye = light.Position;
            var target = light.Position + light.Direction;

            var up = MathUtils.Abs(light.Direction.Y) > 0.99f ? Vector3.UnitZ : Vector3.UnitY;
            var view = Matrix4x4.CreateLookAt(eye, target, up);
            var proj = Matrix4x4.CreatePerspective(fovRadians, 1.0f, 0.1f, light.Range);

            var viewProj = view * proj;

            return viewProj;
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