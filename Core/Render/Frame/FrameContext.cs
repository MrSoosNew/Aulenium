using Core.Render.Data.Textures;

namespace Core.Render.Frame
{
    public class FrameContext
    {
        public int RenderWidth { get; set; }
        public int RenderHeight { get; set; }
        public IFrameCamera ActiveCamera { get; set; }
        public ITarget MainTarget { get; set; }
        public ITarget DepthTarget { get; set; }

        public void Clear()
        {
            ActiveCamera = null;
            MainTarget = null;
            DepthTarget = null;
            RenderWidth = 0;
            RenderHeight = 0;
        }
    }
}