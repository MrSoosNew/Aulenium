using Math.Color;
using Math.Vectors;

namespace Core.Resources.Data.Environments
{
    public struct BackgroundGradientData
    {
        public ColorHDR TopColor;
        public ColorHDR BottomColor;
        public Vector3 Position;
        public float Range;
        public float Smoothness;
        public float Offset;
    }

    public struct BackgroundCubemapData
    {
        public Vector3 Position;
        public float Range;
    }
}