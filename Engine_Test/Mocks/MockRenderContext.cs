using Core.Render.Contract;

namespace Engine_Test.Mocks
{
    public class MockRenderContext : IFrameContext
    {
        public IRenderCamera ActiveCamera { get; set; }
        public IRenderTarget MainTarget { get; set; }
        public IRenderTarget DepthTarget { get; set; }
    }
}