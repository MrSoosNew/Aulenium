using Core.Resources.Data.Textures;
using Math.Color;
using Math.Utilities;

namespace Core.Render.Data.Textures
{
    public enum TextureClearMode 
    { 
        Disable, 
        Color, 
        Depth 
    }

    [Flags]
    public enum TextureBindFlags
    {
        None = 0,
        ShaderResource = 1 << 0,
        RenderTarget = 1 << 1,
        DepthStencil = 1 << 2
    }

    public readonly record struct TextureClearValue(TextureClearMode Mode, ColorHDR Color, float Depth)
    {
        public readonly TextureClearMode Mode = Mode;
        public readonly ColorHDR Color = Color;
        public readonly float Depth = Depth; 
        
        public static TextureClearValue None => new(TextureClearMode.Disable, default, 0.0f); 
        public static TextureClearValue ColorTarget(ColorHDR color) => new(TextureClearMode.Color, color, 0.0f); 
        public static TextureClearValue DepthTarget(float depth = 1.0f) => new(TextureClearMode.Depth, default, depth); 
    }

    public readonly record struct TextureDescription(
        int Width, 
        int Height,
        float ScaleX, 
        float ScaleY,
        TextureClearValue ClearValue,
        TextureFormat Format,
        TextureDimension Dimension,
        TextureBindFlags BindFlags,
        int MipLevels)
    {
        public static TextureDescription FullScreen(
            TextureClearValue clearValue,
             TextureFormat format,
             TextureBindFlags bindFlags,
             TextureDimension dimension,
             int mipLevels)
             => Relative(1.0f, 1.0f, clearValue, format, bindFlags, dimension, mipLevels);

        public static TextureDescription Relative(
            float scaleX,
            float scaleY,
            TextureClearValue clearValue,
            TextureFormat format,
            TextureBindFlags bindFlags,
            TextureDimension dimension,
            int mipLevels)
            => new(0, 0, scaleX, scaleY, clearValue, format, dimension, bindFlags, mipLevels);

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