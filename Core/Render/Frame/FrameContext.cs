using Core.Render.Data.Textures;

namespace Core.Render.Frame
{
    public class FrameContext
    {
        public int RenderWidth { get; set; }
        public int RenderHeight { get; set; }
        public IFrameCamera ActiveCamera { get; set; }
        public ITexture MainTarget { get; set; }
        public ITexture DepthTarget { get; set; }
    }
}