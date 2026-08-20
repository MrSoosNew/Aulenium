using Core.ECS.Components;
using Math.Color;

namespace Content.ECS.Components
{
    public struct MeshRenderer(string meshKey) : IComponent
    {
        public string MeshKey = meshKey;
    }

    public struct MaterialRenderer(string materialKey) : IComponent
    {
        public string MaterialKey = materialKey;
    }

    public struct ShaderRenderer(string shaderKey) : IComponent
    {
        public string ShaderKey = shaderKey;
    }

    public struct BackgroundGradientRenderer(ColorHDR topColor, ColorHDR bottomColor, float smoothness, float offset, float range) : IComponent
    {
        public ColorHDR TopColor = topColor;
        public ColorHDR BottomColor = bottomColor;
        public float Smoothness = smoothness;
        public float Offset = offset;
        public float Range = range;
    }

    public struct BackgroundPanoramaRenderer(float range) : IComponent
    {
        public float Range = range;
    }

    public struct ShadowCaster : IComponent { }

    public struct ShadowReceiver : IComponent { }
}