namespace Core.Render.Graph
{
    public readonly struct TextureHandle : IEquatable<TextureHandle>
    {
        public int Id { get; }

        public TextureHandle(int id) 
        {
            Id = id;
        } 

        public static TextureHandle Invalid => new(-1);
        public bool IsValid => Id >= 0;

        public bool Equals(TextureHandle other) => Id == other.Id;
        public override bool Equals(object obj) => obj is TextureHandle other && ((IEquatable<TextureHandle>)this).Equals(other);
        public override int GetHashCode() => Id;
        public static bool operator ==(TextureHandle left, TextureHandle right) => ((IEquatable<TextureHandle>)left).Equals(right);
        public static bool operator !=(TextureHandle left, TextureHandle right) => !((IEquatable<TextureHandle>)left).Equals(right);
    }
}