namespace Core.Render.Textures
{
    public interface ITexture : IDisposable
    {
        public TextureDescription Description { get; }
        public int Width { get; }
        public int Height { get; }
    }
}