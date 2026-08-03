namespace Core.Render.Data.Textures
{
    public interface ITexture : IDisposable
    {
        public int Width { get; }
        public int Height { get; }
    }
}