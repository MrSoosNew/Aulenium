using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Resources.Data.Environments;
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

    public readonly struct GeometryCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IBuffer IndexBuffer;
        public readonly IMaterial Material;
        public readonly Matrix4x4 WorldMatrix;

        public GeometryCommand(IBuffer vertexBuffer, IBuffer indexBuffer, IMaterial material, Matrix4x4 worldMatrix)
        {
            VertexBuffer = vertexBuffer;
            IndexBuffer = indexBuffer;
            Material = material;
            WorldMatrix = worldMatrix;
        }
    }

    public readonly struct SpotLightCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly SpotLightData Light;

        public SpotLightCommand(IBuffer vertexBuffer, IMaterial material, SpotLightData light)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Light = light;
        }
    }

    public readonly struct PointLightCommand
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

    public readonly struct AmbientLightCommand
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

    public readonly struct DirectionalLightCommand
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

    public readonly struct BackgroundGradientCommand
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

    public readonly struct BackgroundPanoramaCommand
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

    public readonly struct DebugCommand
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