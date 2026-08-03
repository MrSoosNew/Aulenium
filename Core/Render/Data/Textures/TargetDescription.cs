using Core.Resources.Data.Textures;
using Math.Utilities;
using System.Numerics;

namespace Core.Render.Data.Textures
{
    public struct TargetDescription : IEquatable<TargetDescription>
    {
        public float ScaleX { get; set; }
        public float ScaleY { get; set; }
        public TextureFormat Format { get; set; }
        public bool UseMipMaps { get; set; }

        public TargetDescription(float scaleX, float scaleY, TextureFormat format, bool useMipMaps)
        {
            ScaleX = scaleX;
            ScaleY = scaleY;
            Format = format;
            UseMipMaps = useMipMaps;
        }

        public static TargetDescription GetFullSize(TextureFormat format, bool useMipMaps)
        {
            return new TargetDescription(1f, 1f, format, useMipMaps);
        }

        public static TargetDescription GetFalfSize(TextureFormat format, bool useMipMaps)
        {
            return new TargetDescription(0.5f, 0.5f, format, useMipMaps);
        }

        public readonly Vector2 GetRealSize(int renderWidth, int renderHeight)
        {
            int width = (int)MathUtils.Max(1, (renderWidth * ScaleX));
            int height = (int)MathUtils.Max(1, (renderHeight * ScaleY));

            return new Vector2(width, height);
        }

        public readonly bool Equals(TargetDescription other)
        {
            return ScaleX == other.ScaleX &&
                   ScaleY == other.ScaleY &&
                   Format == other.Format &&
                   UseMipMaps == other.UseMipMaps;
        }

        public override readonly bool Equals(object obj) => obj is TargetDescription other && Equals(other);

        public override readonly int GetHashCode()
        {
            return HashCode.Combine(ScaleX, ScaleY, (int)Format, UseMipMaps);
        }

        public static bool operator ==(TargetDescription left, TargetDescription right) => left.Equals(right);
        public static bool operator !=(TargetDescription left, TargetDescription right) => !left.Equals(right);
    }
}
