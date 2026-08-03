namespace Core.Resources.Data.Textures
{
    public struct TextureData
    {
        public byte[] Pixels { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public TextureFormat Format { get; set; }
    }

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

    public class Texture : IResource
    {
        public string Key { get; set; }
        public TextureData Data { get; set; }
    }
}