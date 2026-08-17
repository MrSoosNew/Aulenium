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

    public readonly record struct TextureClearValue(TextureClearMode Mode, int Slice, ColorHDR Color, float Depth)
    {
        public readonly TextureClearMode Mode = Mode;
        public readonly int Slice = Slice;
        public readonly ColorHDR Color = Color;
        public readonly float Depth = Depth; 
        
        public static TextureClearValue None => new(TextureClearMode.Disable, 0, default, 1.0f); 
        public static TextureClearValue ColorTarget(ColorHDR color, int slice = 0) => new(TextureClearMode.Color, slice, color, 1.0f); 
        public static TextureClearValue DepthTarget(float depth = 1.0f, int slice = 0) => new(TextureClearMode.Depth, slice, default, depth); 
    }

    public readonly record struct TextureDescription(
        int Width, 
        int Height,
        int Depth,
        float ScaleX, 
        float ScaleY,
        int ArraySize,
        TextureClearValue ClearValue,
        TextureFormat Format,
        TextureDimension Dimension,
        TextureBindFlags BindFlags,
        int MipLevels)
    {
        public static TextureDescription FullScreen(
             int arraySize,
             TextureClearValue clearValue,
             TextureFormat format,
             TextureBindFlags bindFlags,
             TextureDimension dimension,
             int mipLevels)
             => Relative(1.0f, 1.0f, arraySize, clearValue, format, bindFlags, dimension, mipLevels);

        public static TextureDescription Relative(
            float scaleX,
            float scaleY,
            int arraySize,
            TextureClearValue clearValue,
            TextureFormat format,
            TextureBindFlags bindFlags,
            TextureDimension dimension,
            int mipLevels)
            => new(0, 0, 1, scaleX, scaleY, arraySize, clearValue, format, dimension, bindFlags, mipLevels);

        public static TextureDescription Absolute(
            int width,
            int height,
            int arraySize,
            TextureClearValue clearValue,
            TextureFormat format,
            TextureBindFlags bindFlags,
            TextureDimension dimension,
            int mipLevels)
            => new(width, height, 1, 1, 1, arraySize, clearValue, format, dimension, bindFlags, mipLevels);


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