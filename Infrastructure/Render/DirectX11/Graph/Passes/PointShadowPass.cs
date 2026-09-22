using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States.RenderStates;
using Core.Resources.Data.Lights;
using Core.Resources.Data.Textures;
using Infrastructure.Render.DirectX11.Data.Textures;
using Math.Matrix;

using Math.Vectors;
using System.Runtime.InteropServices;

namespace Infrastructure.Render.DirectX11.Graph.Passes
{
    public class PointShadowPass : IGraphPass
    {
        public string Name => "PointShadow";
        private TextureHandle atlasDepthHandle;

        [StructLayout(LayoutKind.Sequential, Pack = 16)]
        public struct ShadowConstants
        {
            public Matrix4x4 WorldViewProjection;
        }

        private const int MaxLights = 16;
        private const int Resolution = 1024;
        private static readonly Vector3[] Ups = [
                Vector3.Down,      // Для +X
                Vector3.Down,      // Для -X
                Vector3.Backward,  // Для +Y
                Vector3.Forward,   // Для -Y
                Vector3.Up,        // Для +Z
                Vector3.Up         // Для -Z
            ];
        private static readonly Vector3[] Targets = [
                Vector3.Right,    // 0: +X
                Vector3.Left,     // 1: -X
                Vector3.Up,       // 2: +Y
                Vector3.Down,     // 3: -Y
                Vector3.Forward,  // 4: +Z
                Vector3.Backward  // 5: -Z
            ];

        public void Setup(IGraphBuilder builder)
        {
            var sizeDescription = TextureSize.Absolute(Resolution, Resolution);
            var bindFlags = TextureBindFlags.DepthStencil | TextureBindFlags.ShaderResource;

            var desc = new TextureDescription(
                sizeDescription, MaxLights * 6, 1,
                TextureClear.None,
                TextureFormat.Depth24Stencil8,
                TextureDimension.TextureCubeArray,
                bindFlags, 1);

            atlasDepthHandle = builder.Write(builder.CreateTransientTexture("PointShadowAtlas", desc));
            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var lightQueue = frameStorage.GetQueue<PointLightCommand>();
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
                    lightQueue[i] = new PointLightCommand(cmd.VertexBuffer, cmd.Shader, cmd.Light, -1);
                    continue;
                }

                lightQueue[i] = new PointLightCommand(cmd.VertexBuffer, cmd.Shader, cmd.Light, currentSlot);
                int baseSlice = currentSlot * 6;

                for (int face = 0; face < 6; face++)
                {
                    var viewProj = CalculateLightViewProjection(cmd.Light, face);

                    int sliceIndex = baseSlice + face;

                    renderer.SetDepthTargetSliceOnly(atlasTarget, sliceIndex);
                    renderer.ClearDepthTargetSlice(atlasTarget, sliceIndex, 1.0f);

                    foreach (var caster in casterCommands)
                    {
                        var shader = caster.Shader;
                        var mesh = caster.Mesh;
                        var constants = GetShadowConstants(caster, viewProj);

                        shader.SetConstants(constants);

                        renderer.DrawIndexed(mesh.VertexBuffer, mesh.IndexBuffer, shader, mesh.PrimitiveTopology);
                    }
                }

                currentSlot++;
            }

            renderer.SetViewport(0, 0, renderer.FrameContext.Width, renderer.FrameContext.Height);
        }

        private static Matrix4x4 CalculateLightViewProjection(PointLightData light, int face)
        {
            var view = CalculateCubeFaceView(light.Position, face);

            float fov = MathF.PI * 0.5f;
            var proj = Matrix4x4.CreatePerspective(fov, 1.0f, 0.1f, light.Range);

            var viewProj = view * proj;

            return viewProj;
        }

        private static Matrix4x4 CalculateCubeFaceView(Vector3 position, int face)
        {
            return Matrix4x4.CreateLookAt(position, position + Targets[face], Ups[face]);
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