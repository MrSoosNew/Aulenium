namespace Core.Render.Data.Textures
{
    public readonly record struct TextureHandle
    {
        public readonly int Id;

        public TextureHandle(int id) 
        {
            Id = id;
        } 

        public static TextureHandle Invalid => new(-1);

        public bool IsValid => Id >= 0;
    }
}