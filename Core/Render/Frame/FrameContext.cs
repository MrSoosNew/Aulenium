using Core.Render.Data.Textures;

namespace Core.Render.Frame
{
    public class FrameContext
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public IFrameCamera ActiveCamera { get; set; }
        public ITexture MainTarget { get; set; }
        public ITexture DepthTarget { get; set; }
    }
}