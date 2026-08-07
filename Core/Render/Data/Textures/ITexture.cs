using Core.Resources.Data.Textures;

namespace Core.Render.Data.Textures
{
    public interface ITexture : IDisposable
    {
        public TextureDescription Description { get; }
        public int Width => Description.Width;
        public int Height => Description.Height;
        public TextureFormat Format => Description.Format;
        public TextureDimension Dimension => Description.Dimension;
    }
}