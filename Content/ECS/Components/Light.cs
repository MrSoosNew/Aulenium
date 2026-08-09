using Core.ECS.Components;
using Math.Color;

namespace Content.ECS.Components
{
    public struct PointLight(ColorHDR color, float intensity, float range) : IComponent
    {
        public ColorHDR Color { get; set; } = color;
        public float Intensity { get; set; } = intensity;
        public float Range { get; set; } = range;
    }

    public struct SpotLight(ColorHDR color, float intensity, float range, float innerAngle, float outerAngle) : IComponent
    {
        public ColorHDR Color { get; set; } = color;
        public float Intensity { get; set; } = intensity;
        public float Range { get; set; } = range;
        public float InnerAngle { get; set; } = innerAngle;
        public float OuterAngle { get; set; } = outerAngle;
    }

    public struct AmbientLight(ColorHDR color, float intensity, float range) : IComponent
    {
        public ColorHDR Color { get; set; } = color;
        public float Intensity { get; set; } = intensity;
        public float Range { get; set; } = range;
    }

    public struct DirectionalLight(ColorHDR color, float intensity, float range) : IComponent
    {
        public ColorHDR Color { get; set; } = color;
        public float Intensity { get; set; } = intensity;
        public float Range { get; set; } = range;
    }
}