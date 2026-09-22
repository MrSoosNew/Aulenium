using Core.Math.Color;
using Core.Math.Vectors;

namespace Core.Resource.Environments
{
    public readonly record struct BackgroundGradientData
    {
        public readonly ColorHDR TopColor;
        public readonly ColorHDR BottomColor;
        public readonly Vector3 Position;
        public readonly float Range;
        public readonly float Smoothness;
        public readonly float Offset;

        public BackgroundGradientData(ColorHDR topColor, ColorHDR bottomColor, Vector3 position, float range, float smoothness, float offset)
        {
            TopColor = topColor;
            BottomColor = bottomColor;
            Position = position;
            Range = range;
            Smoothness = smoothness;
            Offset = offset;
        }
    }

    public readonly record struct BackgroundCubemapData
    {
        public readonly Vector3 Position;
        public readonly float Range;

        public BackgroundCubemapData(Vector3 position, float range)
        {
            Position = position;
            Range = range;
        }
    }
}