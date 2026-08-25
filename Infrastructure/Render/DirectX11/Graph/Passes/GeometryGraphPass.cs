using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.Graph;
using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;
using Core.Resources.Data.Textures;
using Engine.Render.Graph;
using Infrastructure.Render.DirectX11.Data.Textures;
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

        private readonly D3D11Texture[] pendingTargets = new D3D11Texture[3];

        public void Setup(IGraphBuilder builder)
        {
            var bindFlags = TextureBindFlags.RenderTarget | TextureBindFlags.ShaderResource;

            var sizeDescription = TextureSize.FullScreen(1, 1);

            var albedoDesc = new TextureDescription(
                sizeDescription, 1, 1,
                TextureClear.ColorTarget(ColorHDR.Black), 
                TextureFormat.Rgba32, 
                TextureDimension.Texture2D, 
                bindFlags, 1);

            var normalDesc = new TextureDescription(
                sizeDescription, 1, 1, 
                TextureClear.ColorTarget(new ColorHDR(0.5f, 0.5f, 1.0f, 1.0f)), 
                TextureFormat.Rgba16_Float,
                TextureDimension.Texture2D, 
                bindFlags, 1);

            var pbrDesc = new TextureDescription(
                sizeDescription, 1, 1, 
                TextureClear.ColorTarget(ColorHDR.Black), 
                TextureFormat.Rgba32, 
                TextureDimension.Texture2D,
                bindFlags, 1);

            albedoHandle = builder.Write(builder.CreateTransientTexture("Albedo", albedoDesc));
            normalHandle = builder.Write(builder.CreateTransientTexture("Normal", normalDesc));
            pbrHandle = builder.Write(builder.CreateTransientTexture("PBR", pbrDesc));

            depthHandle = builder.Write(builder.GetExternalTexture(RenderGraphResources.DepthTarget));

            builder.NeverCull();
        }

        public void Execute(GraphContext context, FrameStorage frameStorage)
        {
            var commands = frameStorage.GetQueue<GeometryCommand>().GetCommands();
            if (commands.IsEmpty)
                return;

            var renderer = context.Renderer;

            pendingTargets[0] = (D3D11Texture)context.GetTexture(albedoHandle);
            pendingTargets[1] = (D3D11Texture)context.GetTexture(normalHandle);
            pendingTargets[2] = (D3D11Texture)context.GetTexture(pbrHandle);
            var depthTarget = context.GetTexture(depthHandle);

            renderer.SetDepthStencilState(DefaultRenderState.OpaqueDepth);
            renderer.SetColorsAndDepthTargets(pendingTargets, depthTarget);

            var camera = renderer.FrameContext.ActiveCamera;

            foreach (var command in commands)
            {
                var shader = command.Shader;

                var constants = GetGeometryConstants(command, camera);

                shader.SetConstants(constants);
                shader.SetTexture(0, command.Material.AlbedoTexture);
                shader.SetTexture(1, command.Material.NormalTexture);
                shader.SetSampler(0, DefaultSamplerStates.AnisotropicWrap);

                renderer.DrawIndexed(command.Mesh.VertexBuffer, command.Mesh.IndexBuffer, shader, command.Mesh.PrimitiveTopology);
            }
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