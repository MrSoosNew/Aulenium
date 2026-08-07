using Math.Color;

namespace Core.ECS.Components.Types
{
    public struct MeshRenderer : IComponent
    {
        public string MeshKey;

        public MeshRenderer(string meshKey)
        {
            MeshKey = meshKey;
        }
    }

    public struct MaterialRenderer : IComponent
    {
        public string MaterialKey;

        public MaterialRenderer(string materialKey)
        {
            MaterialKey = materialKey;
        }
    }

    public struct BackgroundGradientRenderer : IComponent
    {
        public ColorHDR TopColor;
        public ColorHDR BottomColor;
        public float Smoothness;
        public float Offset;
        public float Range;

        public BackgroundGradientRenderer(ColorHDR topColor, ColorHDR bottomColor, float smoothness, float offset, float range)
        {
            TopColor = topColor;
            BottomColor = bottomColor;
            Smoothness = smoothness;
            Offset = offset;
            Range = range;
        }
    }

    public struct BackgroundPanoramaRenderer : IComponent
    {
        public float Range;

        public BackgroundPanoramaRenderer(float range)
        {
            Range = range;
        }
    }

    public struct ShadowCaster : IComponent { }

    public struct ShadowReceiver : IComponent { }
}