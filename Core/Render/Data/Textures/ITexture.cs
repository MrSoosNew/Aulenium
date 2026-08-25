namespace Core.Render.Data.Textures
{
    public interface ITexture : IDisposable
    {
        public TextureDescription Description { get; }
        public int Width => Description.Size.Width;
        public int Height => Description.Size.Height;
    }
}