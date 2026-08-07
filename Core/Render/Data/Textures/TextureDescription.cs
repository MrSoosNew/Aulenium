using Core.Resources.Data.Textures;
using Math.Utilities;

namespace Core.Render.Data.Textures
{
    [Flags]
    public enum TextureBindFlags
    {
        None = 0,
        ShaderResource = 1 << 0,
        RenderTarget = 1 << 1,
        DepthStencil = 1 << 2
    }

    public readonly record struct TextureDescription(
        int Width = 0, 
        int Height = 0,
        float ScaleX = 0f, 
        float ScaleY = 0f,
        TextureFormat Format = TextureFormat.Rgba32,
        TextureDimension Dimension = TextureDimension.Texture2D,
        TextureBindFlags BindFlags = TextureBindFlags.ShaderResource,
        int MipLevels = 1)
    {
        public static TextureDescription FullScreen(
             TextureFormat format,
             TextureBindFlags bindFlags = TextureBindFlags.ShaderResource,
             TextureDimension dimension = TextureDimension.Texture2D)
             => Relative(1.0f, 1.0f, format, bindFlags, dimension);

        public static TextureDescription Relative(
            float scaleX,
            float scaleY,
            TextureFormat format,
            TextureBindFlags bindFlags = TextureBindFlags.ShaderResource,
            TextureDimension dimension = TextureDimension.Texture2D)
            => new(Width: 0, Height: 0, ScaleX: scaleX, ScaleY: scaleY, Format: format, Dimension: dimension, BindFlags: bindFlags);

        public TextureDescription Resolve(int screenWidth, int screenHeight)
        {
            if (ScaleX > 0f && ScaleY > 0f)
            {
                int resolvedWidth = (int)MathUtils.Max(1, screenWidth * ScaleX);
                int resolvedHeight = (int)MathUtils.Max(1, screenHeight * ScaleY);

                return this with 
                { 
                    Width = resolvedWidth, 
                    Height = resolvedHeight, 
                    ScaleX = 0f, 
                    ScaleY = 0f 
                };
            }

            return this;
        }
    }
}