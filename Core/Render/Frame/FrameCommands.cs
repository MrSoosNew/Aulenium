using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Render.Data.Shaders;
using Core.Resources.Data.Environments;
using Core.Resources.Data.Lights;
using Math.Matrix;
using Math.Vectors;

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
        public readonly IShaderProgram Shader;
        public readonly Matrix4x4 WorldMatrix;

        public GeometryCommand(IMesh mesh, IMaterial material, IShaderProgram shader, Matrix4x4 worldMatrix)
        {
            Mesh = mesh;
            Material = material;
            Shader = shader;
            WorldMatrix = worldMatrix;
        }
    }

    public readonly record struct ShadowCasterCommand : IFrameCommand
    {
        public readonly IMesh Mesh;
        public readonly IShaderProgram Shader;
        public readonly Matrix4x4 WorldMatrix;

        public ShadowCasterCommand(IMesh mesh, IShaderProgram shader, Matrix4x4 world) 
        { 
            Mesh = mesh;
            Shader = shader;
            WorldMatrix = world; 
        }
    }

    public readonly record struct SpotLightCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IShaderProgram Shader;
        public readonly SpotLightData Light;

        public readonly int ShadowAtlasIndex;
        public readonly Matrix4x4 WorldToLightClip;

        public SpotLightCommand(IBuffer vertexBuffer, IShaderProgram shader, SpotLightData light, int shadowAtlasIndex = -1, Matrix4x4 worldToLightClip = default)
        {
            VertexBuffer = vertexBuffer;
            Shader = shader;
            Light = light;
            ShadowAtlasIndex = shadowAtlasIndex;
            WorldToLightClip = worldToLightClip;
        }
    }

    public readonly record struct PointLightCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IShaderProgram Shader;
        public readonly PointLightData Light;

        public readonly int ShadowAtlasIndex;

        public PointLightCommand(IBuffer vertexBuffer, IShaderProgram shader, PointLightData light, int shadowAtlasIndex = -1)
        {
            VertexBuffer = vertexBuffer;
            Shader = shader;
            Light = light;

            ShadowAtlasIndex = shadowAtlasIndex;
        }
    }

    public readonly record struct AmbientLightCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IShaderProgram Shader;
        public readonly AmbientLightData Light;

        public AmbientLightCommand(IBuffer vertexBuffer, IShaderProgram shader, AmbientLightData light)
        {
            VertexBuffer = vertexBuffer;
            Shader = shader;
            Light = light;
        }
    }

    public readonly record struct DirectionalLightCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IShaderProgram Shader;
        public readonly DirectionalLightData Light;
        public readonly Matrix4x4[] CascadeViewProjections;
        public readonly Vector4 CascadeSplitDepths;
        public readonly float SplitLambda;

        public DirectionalLightCommand(
            IBuffer vertexBuffer, 
            IShaderProgram shader,
            DirectionalLightData light, 
            Matrix4x4[] cascadeViewProjections = null, 
            Vector4 cascadeSplitDepths = default,
            float splitLambda = 0.4f)
        {
            VertexBuffer = vertexBuffer;
            Shader = shader;
            Light = light;

            CascadeViewProjections = cascadeViewProjections;
            CascadeSplitDepths = cascadeSplitDepths;
            SplitLambda = splitLambda;
        }
    }

    public readonly record struct BackgroundGradientCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IShaderProgram Shader;
        public readonly BackgroundGradientData Data;

        public BackgroundGradientCommand(IBuffer vertexBuffer, IShaderProgram shader, BackgroundGradientData data)
        {
            VertexBuffer = vertexBuffer;
            Shader = shader;
            Data = data;
        }
    }

    public readonly record struct BackgroundPanoramaCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly IShaderProgram Shader;
        public readonly BackgroundCubemapData Data;

        public BackgroundPanoramaCommand(IBuffer vertexBuffer, IMaterial material, IShaderProgram shader, BackgroundCubemapData data)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Shader = shader;
            Data = data;
        }
    }

    public readonly record struct DebugCommand : IFrameCommand
    {
        public readonly IBuffer VertexBuffer;
        public readonly IShaderProgram Shader;
        public readonly float NearPlane;
        public readonly float FarPlane;
        public readonly DebugMode Mode;

        public DebugCommand(IBuffer vertexBuffer, IShaderProgram shader, float nearPlane, float farPlane, DebugMode mode)
        {
            VertexBuffer = vertexBuffer;
            Shader = shader;
            NearPlane = nearPlane;
            FarPlane = farPlane;
            Mode = mode;
        }
    }
}