namespace Framework.Render
{
    public class RenderOptions
    {
        public nint WindowHandle { get; set; } = nint.Zero;
        public int Width { get; set; } = 1920;
        public int Height { get; set; } = 1080;
        public bool VSync { get; set; } = true;
        public string ShaderCachePath { get; set; } = "Resources/Shaders/Cache";
        public int MaxAnisotropy { get; set; } = 16;
    }
}