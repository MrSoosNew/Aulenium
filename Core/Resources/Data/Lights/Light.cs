using Math.Color;
using Math.Utilities;
using Math.Vectors;

namespace Core.Resources.Data.Lights
{
    public struct SpotLightData
    {
        public Vector3 Position { get; set; }
        public Vector3 Direction { get; set; }
        public ColorHDR Color { get; set; }
        public float Intensity { get; set; }
        public float Range { get; set; }
        public float InnerAngle { get; set; }
        public float OuterAngle { get; set; }

        public readonly float InnerCos => MathUtils.Cos(InnerAngle * MathUtils.DegToRad);
        public readonly float OuterCos => MathUtils.Cos(OuterAngle * MathUtils.DegToRad);
    }

    public struct PointLightData
    {
        public Vector3 Position { get; set; }
        public ColorHDR Color { get; set; }
        public float Intensity { get; set; }
        public float Range { get; set; }
    }

    public struct AmbientLightData
    {
        public ColorHDR Color { get; set; }
        public float Intensity { get; set; }
        public float Range { get; set; }
    }

    public struct DirectionalLightData
    {
        public Vector3 Direction { get; set; }
        public ColorHDR Color { get; set; }
        public float Intensity { get; set; }
        public float Range { get; set; }
    }
}