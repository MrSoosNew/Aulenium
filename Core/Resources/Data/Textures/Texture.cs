namespace Core.Resources.Data.Textures
{
    public enum TextureFormat
    {
        Rgba32,
        Bgra32,
        R8,
        BC7,
        Rgba16_Float,
        Depth24Stencil8,
        Depth32Float
    }

    public enum TextureDimension
    {
        Texture2D,
        TextureCube,
        Texture3D
    }

    public struct TextureMetaData
    {
        public string Source { get; set; }
        public TextureDimension Dimension { get; set; }
        public TextureFormat Format { get; set; }
        public int MipLevels { get; set; }
    }

    public struct TextureData
    {
        public byte[] Pixels { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public class Texture : IResource
    {
        public string Key { get; set; }
        public TextureData Data { get; set; }
        public TextureMetaData MetaData { get; set; }
    }
}