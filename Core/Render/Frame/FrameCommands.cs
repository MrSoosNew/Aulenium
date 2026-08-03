using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Resources.Data.Lights;
using Math.Matrix;

namespace Core.Render.Frame
{
    public enum RenderQueue
    {
        Background = 0,
        Geometry = 100,
        Light = 200,
        Transparent = 300,
        Overlay = 400 
    }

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
        public readonly RenderQueue Queue;
        public readonly IBuffer VertexBuffer;
        public readonly IBuffer IndexBuffer;
        public readonly IMaterial Material;
        public readonly Matrix4x4 WorldMatrix;

        public GeometryCommand(
            IBuffer vertexBuffer,
            IBuffer indexBuffer,
            IMaterial material,
            Matrix4x4 worldMatrix,
            RenderQueue queue = RenderQueue.Geometry)
        {
            VertexBuffer = vertexBuffer;
            IndexBuffer = indexBuffer;
            Material = material;
            WorldMatrix = worldMatrix;
            Queue = queue;
        }
    }

    public readonly struct SpotLightCommand
    {
        public readonly RenderQueue Queue;
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly SpotLightData Light;

        public SpotLightCommand(
            IBuffer vertexBuffer,
            IMaterial material,
            SpotLightData light,
            RenderQueue queue = RenderQueue.Light)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Light = light;
            Queue = queue;
        }
    }

    public readonly struct PointLightCommand
    {
        public readonly RenderQueue Queue;
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly PointLightData Light;

        public PointLightCommand(
            IBuffer vertexBuffer,
            IMaterial material,
            PointLightData light,
            RenderQueue queue = RenderQueue.Light)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Light = light;
            Queue = queue;
        }
    }

    public readonly struct AmbientLightCommand
    {
        public readonly RenderQueue Queue;
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly AmbientLightData Light;

        public AmbientLightCommand(
            IBuffer vertexBuffer,
            IMaterial material,
            AmbientLightData light,
            RenderQueue queue = RenderQueue.Light)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Light = light;
            Queue = queue;
        }
    }

    public readonly struct DirectionalLightCommand
    {
        public readonly RenderQueue Queue;
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly DirectionalLightData Light;

        public DirectionalLightCommand(
            IBuffer vertexBuffer,
            IMaterial material,
            DirectionalLightData light,
            RenderQueue queue = RenderQueue.Light)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            Light = light;
            Queue = queue;
        }
    }

    public readonly struct DebugCommand
    {
        public readonly RenderQueue Queue;
        public readonly IBuffer VertexBuffer;
        public readonly IMaterial Material;
        public readonly float NearPlane;
        public readonly float FarPlane;
        public readonly DebugMode Mode;

        public DebugCommand(
            IBuffer vertexBuffer,
            IMaterial material,
            float nearPlane = 0.1f,
            float farPlane = 100,
            DebugMode mode = DebugMode.Depth,
            RenderQueue queue = RenderQueue.Light)
        {
            VertexBuffer = vertexBuffer;
            Material = material;
            NearPlane = nearPlane;
            FarPlane = farPlane;
            Mode = mode;
            Queue = queue;
        }
    }
}