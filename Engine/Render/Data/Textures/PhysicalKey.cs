using Core.Resources.Data.Textures;

namespace Engine.Render.Data.Textures
{
    public struct PhysicalKey : IEquatable<PhysicalKey>
    {
        public PhysicalKey(int width, int height, TextureFormat format, bool useMipMaps)
        {
            Width = width;
            Height = height;
            Format = format;
            UseMipMaps = useMipMaps;
        }

        public int Width { get; set; }
        public int Height { get; set; }
        public TextureFormat Format { get; set; }
        public bool UseMipMaps { get; set; }

        public readonly bool Equals(PhysicalKey other) 
        {
            return
                Width == other.Width &&
                Height == other.Height &&
                Format == other.Format &&
                UseMipMaps == other.UseMipMaps;
        }
        public override readonly bool Equals(object obj) => obj is PhysicalKey other && ((IEquatable<PhysicalKey>)this).Equals(other);
        public override readonly int GetHashCode()
        {
            return HashCode.Combine(Width, Height, Format, UseMipMaps);
        }
        public static bool operator ==(PhysicalKey left, PhysicalKey right) => ((IEquatable<PhysicalKey>)left).Equals(right);
        public static bool operator !=(PhysicalKey left, PhysicalKey right) => !((IEquatable<PhysicalKey>)left).Equals(right);
    }
}
