namespace Core.Resource.Textures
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
        Texture1D,
        Texture2D,
        Texture2DArray,
        Texture3D,
        TextureCube,
        TextureCubeArray

    }

    public readonly record struct TextureMetaData
    {
        public readonly string TextureKey;
        public readonly TextureDimension Dimension;
        public readonly TextureFormat Format;
        public readonly int MipLevels;

        public TextureMetaData(string textureKey, TextureDimension dimension, TextureFormat format, int mipLevels)
        {
            TextureKey = textureKey;
            Dimension = dimension;
            Format = format; 
            MipLevels = mipLevels;
        }
    }

    public readonly record struct TextureData
    {
        public readonly byte[] Pixels;
        public readonly int Width;
        public readonly int Height;

        public TextureData(byte[] pixels, int width, int height)
        {
            Pixels = pixels;
            Width = width; 
            Height = height;
        }
    }

    public class Texture(string key, TextureData data, TextureMetaData metaData, string fullPath = "") : IResource
    {
        public string Key => key;
        public string FullPath => fullPath;
        public TextureData Data => data;
        public TextureMetaData MetaData => metaData;
    }
}