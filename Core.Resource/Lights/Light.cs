using Core.Math.Color;
using Core.Math.Utilities;
using Core.Math.Vectors;

namespace Core.Resource.Lights
{
    public readonly record struct SpotLightData
    {
        public readonly Vector3 Position;
        public readonly Vector3 Direction;
        public readonly ColorHDR Color;
        public readonly float Intensity;
        public readonly float Range;
        public readonly float InnerAngle;
        public readonly float OuterAngle;
        public readonly float InnerCos => MathUtils.Cos(InnerAngle * MathUtils.DegToRad);
        public readonly float OuterCos => MathUtils.Cos(OuterAngle * MathUtils.DegToRad);

        public SpotLightData(Vector3 position, Vector3 direction, ColorHDR color, float intensity, float range, float innerAngle, float outerAngle)
        {
            Position = position;
            Direction = direction;
            Color = color;
            Intensity = intensity;
            Range = range;
            InnerAngle = innerAngle;
            OuterAngle = outerAngle;
        }
    }

    public readonly record struct PointLightData
    {
        public readonly Vector3 Position;
        public readonly ColorHDR Color;
        public readonly float Intensity;
        public readonly float Range;

        public PointLightData(Vector3 position, ColorHDR color, float intensity, float range)
        {
            Position = position;
            Color = color;
            Intensity = intensity;
            Range = range;
        }
    }

    public readonly record struct AmbientLightData
    {
        public readonly Vector3 Position;
        public readonly ColorHDR Color;
        public readonly float Intensity;
        public readonly float Range;

        public AmbientLightData(Vector3 position, ColorHDR color, float intensity, float range)
        {
            Position= position;
            Color = color;
            Intensity = intensity;
            Range = range;
        }
    }

    public readonly record struct DirectionalLightData
    {
        public readonly Vector3 Position;
        public readonly Vector3 Direction;
        public readonly ColorHDR Color;
        public readonly float Intensity;
        public readonly float Range;

        public DirectionalLightData(Vector3 position, Vector3 direction, ColorHDR color, float intensity, float range)
        {
            Position = position;
            Direction = direction;
            Color = color;
            Intensity = intensity;
            Range = range;
        }
    }
}