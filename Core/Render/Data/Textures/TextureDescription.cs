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

    public enum TextureSizeMode
    {
        FullScreen,
        Relative,
        Absolute
    }

    [Flags]
    public enum TextureBindFlags
    {
        None = 0,
        ShaderResource = 1 << 0,
        RenderTarget = 1 << 1,
        DepthStencil = 1 << 2
    }

    public readonly record struct TextureClear(TextureClearMode Mode, int Slice, ColorHDR Color, float Depth)
    {
        public readonly TextureClearMode Mode = Mode;
        public readonly int Slice = Slice;
        public readonly ColorHDR Color = Color;
        public readonly float Depth = Depth; 
        
        public static TextureClear None 
            => new(TextureClearMode.Disable, 0, default, 1.0f); 

        public static TextureClear ColorTarget(ColorHDR color, int slice = 0) 
            => new(TextureClearMode.Color, slice, color, 1.0f); 

        public static TextureClear DepthTarget(float depth = 1.0f, int slice = 0) 
            => new(TextureClearMode.Depth, slice, default, depth); 
    }

    public readonly record struct TextureSize(TextureSizeMode Mode, float ScaleX, float ScaleY, int Width, int Height)
    {
        public static TextureSize FullScreen(float scaleX = 1f, float scaleY = 1f)
            => new(TextureSizeMode.FullScreen, scaleX, scaleY, 0, 0);

        public static TextureSize Relative(float scaleX, float scaleY)
            => new(TextureSizeMode.Relative, scaleX, scaleY, 0, 0);

        public static TextureSize Absolute(int width, int height)
            => new(TextureSizeMode.Absolute, 1f, 1f, width, height);
    }

    public readonly record struct TextureDescription(
        TextureSize Size,
        int ArraySize,
        int Depth,
        TextureClear ClearValue,
        TextureFormat Format,
        TextureDimension Dimension,
        TextureBindFlags BindFlags,
        int MipLevels)
    {
        public TextureDescription Resolve(int screenWidth, int screenHeight)
        {
            if (Size.Mode == TextureSizeMode.Absolute)
                return this;

            int w = Size.Mode == TextureSizeMode.FullScreen ? screenWidth : (int)(screenWidth * Size.ScaleX);
            int h = Size.Mode == TextureSizeMode.FullScreen ? screenHeight : (int)(screenHeight * Size.ScaleY);

            return this with 
            { 
                Size = new TextureSize(
                    TextureSizeMode.Absolute, 
                    1f, 1f, 
                    (int)MathUtils.Max(1, w), 
                    (int)MathUtils.Max(1, h)) 
            };
        }
    }
}