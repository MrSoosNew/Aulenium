using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States.RenderStates;
using Core.Resources.Data.Lights;
using Core.Resources.Data.Textures;
using Infrastructure.Render.DirectX11.Data.Textures;
using Math.Matrix;
using Math.Vectors;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Vortice.Mathematics;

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

        private const int GridSize = 4; // 4x4 = 16 источников
        private const int MaxLights = GridSize * GridSize;
        private const int AtlasResolution = 2048;

        public void Setup(IGraphBuilder builder)
        {
            var bindFlags = TextureBindFlags.DepthStencil | TextureBindFlags.ShaderResource;

            var desc = TextureDescription.Absolute(
                AtlasResolution, AtlasResolution, MaxLights, 
                TextureClearValue.DepthTarget(1.0f),
                TextureFormat.Depth32Float, bindFlags, 
                TextureDimension.Texture2DArray, 1);

            atlasDepthHandle = builder.Write(builder.CreateTransientTexture("ShadowAtlasDepth", desc));

            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var lightCommands = frameStorage.GetQueue<SpotLightCommand>().GetCommands();
            var casterCommands = frameStorage.GetQueue<ShadowCasterCommand>().GetCommands();
            if (lightCommands.IsEmpty || casterCommands.IsEmpty) return;

            var renderer = context.Renderer;
            var atlasTarget = (D3D11Texture)context.GetTexture(atlasDepthHandle);
            var shader = renderer.ResourceService.GetShader("shadow_caster.hlsl");
            int slotResolution = atlasTarget.Description.Width / GridSize;

            renderer.SetDepthStencilState(DefaultRenderState.OpaqueDepth);
            renderer.SetDepthTargetOnly(atlasTarget);

            int currentSlot = 0;

            foreach (var lightCmd in lightCommands)
            {
                if (currentSlot >= MaxLights)
                {
                    lightCmd.ShadowAtlasIndex = -1;
                    continue;
                }

                lightCmd.ShadowAtlasIndex = currentSlot;
                lightCmd.WorldToLightClip = CalculateLightViewProjection(lightCmd.Light);

                int col = currentSlot % GridSize;
                int row = currentSlot / GridSize;
                var viewport = new Rect(col * slotResolution, row * slotResolution, slotResolution, slotResolution);

                renderer.SetViewport((int)viewport.X, (int)viewport.Y, (int)viewport.Width, (int)viewport.Height);
                renderer.SetScissorRect(viewport.X, viewport.Y, viewport.Width, viewport.Height);

                foreach (var caster in casterCommands)
                {
                    shader.SetConstants(new ShadowConstants { WorldViewProjection = caster.WorldMatrix * lightCmd.WorldToLightClip });
                    renderer.DrawIndexed(caster.Mesh.VertexBuffer, caster.Mesh.IndexBuffer, shader, null, caster.Mesh.PrimitiveTopology);
                }

                currentSlot++;
            }

            renderer.SetViewport(0, 0, renderer.FrameContext.Width, renderer.FrameContext.Height);
            renderer.SetScissorRect(0, 0, renderer.FrameContext.Width, renderer.FrameContext.Height);
        }

        private static Matrix4x4 CalculateLightViewProjection(SpotLightData light)
        {
            var view = Matrix4x4.CreateLookAt(light.Position, light.Position + light.Direction, Vector3.Up);
            var proj = Matrix4x4.CreatePerspective(light.OuterAngle * 2.0f, 1.0f, 0.1f, light.Range);

            return view * proj;
        }
    }
}
