using Core.ECS.Components;
using Math.Color;

namespace Core.ECS.Components.Types
{
    public struct PointLight : IComponent
    {
        public ColorHDR Color { get; set; }
        public float Intensity { get; set; }
        public float Range { get; set; }

        public PointLight(ColorHDR color, float intensity, float range)
        {
            Color = color;
            Intensity = intensity;
            Range = range;
        }
    }

    public struct SpotLight : IComponent
    {
        public ColorHDR Color { get; set; }
        public float Intensity { get; set; }
        public float Range { get; set; }
        public float InnerAngle { get; set; }
        public float OuterAngle { get; set; }

        public SpotLight(ColorHDR color, float intensity, float range, float innerAngle, float outerAngle)
        {
            Color = color;
            Intensity = intensity;
            Range = range;
            InnerAngle = innerAngle;
            OuterAngle = outerAngle;
        }
    }

    public struct AmbientLight : IComponent
    {
        public ColorHDR Color { get; set; }
        public float Intensity { get; set; }
        public float Range { get; set; }

        public AmbientLight(ColorHDR color, float intensity, float range)
        {
            Color = color;
            Intensity = intensity;
            Range = range;
        }
    }

    public struct DirectionalLight : IComponent
    {
        public ColorHDR Color { get; set; }
        public float Intensity { get; set; }
        public float Range { get; set; }

        public DirectionalLight(ColorHDR color, float intensity, float range)
        {
            Color = color;
            Intensity = intensity;
            Range = range;
        }
    }
}