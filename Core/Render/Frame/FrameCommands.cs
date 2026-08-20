using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Resources.Data.Environments;
using Core.Resources.Data.Geometries;
using Core.Resources.Data.Lights;
using Math.Matrix;

namespace Core.Render.Frame
{
    public enum DebugMode
    {
        Depth,
        Texture,
        Normal,
        PBR,
        UV
    }

    public readonly record struct GeometryCommand : IFrameCommand
    {
        public readonly IMesh Mesh;
        public readonly IMaterial Material;
        public readonly Matrix4x4 WorldMatrix;

        public GeometryCommand(IMesh mesh, IMaterial material, Matrix4x4 worldMatrix)
        {
            Mesh = mesh;
            Material = material;
            WorldMatrix = worldMatrix;
        }
    }

    public readonly record struct ShadowCasterCommand : IFrameCommand
    {
        public readonly IMesh Mesh;
        public readonly Matrix4x4 WorldMatrix;

        public ShadowCasterCommand(IMesh mesh, Matrix4x4 world) 
        { 
            Mesh = mesh; 
            WorldMatrix = world; 
        }
    }

    public readonly record struct SpotLightCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly SpotLightData Light;

        public readonly int ShadowAtlasIndex;
        public readonly Matrix4x4 WorldToLightClip;

        public SpotLightCommand(IBuffer vertexBuffer, IMaterial material, SpotLightData light)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Light = light;

            ShadowAtlasIndex = -1;
            WorldToLightClip = Matrix4x4.Identity;
        }
    }

    public readonly record struct PointLightCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly PointLightData Light;

        public PointLightCommand(IBuffer vertexBuffer, IMaterial material, PointLightData light)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Light = light;
        }
    }

    public readonly record struct AmbientLightCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly AmbientLightData Light;

        public AmbientLightCommand(IBuffer vertexBuffer, IMaterial material, AmbientLightData light)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Light = light;
        }
    }

    public readonly record struct DirectionalLightCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly DirectionalLightData Light;

        public DirectionalLightCommand(IBuffer vertexBuffer, IMaterial material, DirectionalLightData light)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Light = light;
        }
    }

    public readonly record struct BackgroundGradientCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly BackgroundGradientData Data;

        public BackgroundGradientCommand(IBuffer vertexBuffer, IMaterial material, BackgroundGradientData data)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Data = data;
        }
    }

    public readonly record struct BackgroundPanoramaCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly BackgroundCubemapData Data;

        public BackgroundPanoramaCommand(IBuffer vertexBuffer, IMaterial material, BackgroundCubemapData data)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Data = data;
        }
    }

    public readonly record struct DebugCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly float NearPlane;
        public readonly float FarPlane;
        public readonly DebugMode Mode;

        public DebugCommand(IBuffer vertexBuffer, IMaterial material, float nearPlane, float farPlane, DebugMode mode)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            NearPlane = nearPlane;
            FarPlane = farPlane;
            Mode = mode;
        }
    }
}