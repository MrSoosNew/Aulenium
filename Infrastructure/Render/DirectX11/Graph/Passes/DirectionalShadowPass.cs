using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States.RenderStates;
using Core.Resources.Data.Textures;
using Infrastructure.Render.DirectX11.Data.Textures;
using Infrastructure.Render.DirectX11.Graph.Passes.Shadows;
using Math.Matrix;
using Math.Vectors;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Infrastructure.Render.DirectX11.Graph.Passes
{
    public class DirectionalShadowPass : IGraphPass
    {
        public string Name => "DirectionalShadow";
        private TextureHandle atlasDepthHandle;

        [StructLayout(LayoutKind.Sequential, Pack = 16)]
        public struct ShadowConstants
        {
            public Matrix4x4 WorldViewProjection;
        }

        public const int CascadeCount = 4;
        private const int Resolution = 4096;

        public void Setup(IGraphBuilder builder)
        {
            var bindFlags = TextureBindFlags.DepthStencil | TextureBindFlags.ShaderResource;

            var desc = new TextureDescription(
                TextureSize.Absolute(Resolution, Resolution), CascadeCount, 1,
                TextureClear.None,
                TextureFormat.Depth24Stencil8,
                TextureDimension.Texture2DArray,
                bindFlags, 1);

            atlasDepthHandle = builder.Write(builder.CreateTransientTexture("DirectionalShadowAtlas", desc));
            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var lightQueue = frameStorage.GetQueue<DirectionalLightCommand>();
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

            var cmd = lightCommands[0];
            var inverseVP = camera.ViewProjectionMatrix.Inverse();

            var cameraToLight = (cmd.Light.Position - camera.WorldPosition).Length();
            var maxShadowDistance = cmd.Light.Range + cameraToLight;

            var splits = ShadowCascades.CalculateSplitDepths(camera.NearPlane, maxShadowDistance, CascadeCount, cmd.SplitLambda);

            var viewProjections = new Matrix4x4[CascadeCount];
            float start = camera.NearPlane;

            for (int i = 0; i < CascadeCount; i++)
            {
                viewProjections[i] = CalculateViewProjection(inverseVP, start, splits[i], camera, cmd.Light.Direction, i);

                renderer.SetDepthTargetSliceOnly(atlasTarget, i);
                renderer.ClearDepthTargetSlice(atlasTarget, i, 1.0f);

                foreach (var caster in casterCommands)
                {
                    var constants = GetShadowConstants(caster, viewProjections[i]);

                    caster.Shader.SetConstants(constants);

                    renderer.DrawIndexed(caster.Mesh.VertexBuffer, caster.Mesh.IndexBuffer, caster.Shader, caster.Mesh.PrimitiveTopology);
                }
                start = splits[i];
            }

            lightQueue[0] = new DirectionalLightCommand(
                cmd.VertexBuffer, cmd.Shader, cmd.Light, viewProjections,
                new Vector4(splits[0], splits[1], splits[2], splits[3]));

            renderer.SetViewport(0, 0, renderer.FrameContext.Width, renderer.FrameContext.Height);
        }

        private static Matrix4x4 CalculateViewProjection(
            Matrix4x4 inverseVP, float start, float split, 
            IFrameCamera camera, Vector3 lightDirection, int index)
        {
            var corners = ShadowCascades.GetFrustumSliceCorners(inverseVP, start, split, camera.NearPlane, camera.FarPlane);

            var viewProjection = ShadowCascades.CalculateCascadeViewProjection(corners, camera.WorldPosition, lightDirection, Resolution, index);

            return viewProjection;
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