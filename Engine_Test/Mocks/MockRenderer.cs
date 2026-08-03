using Core.Render.Contract;
using Core.Render.Contract.States;
using Math.Color;
using static Core.Render.RenderStateDescription;

namespace Engine_Test.Mocks
{
    public class MockRenderer : IRenderer
    {
        public int BeginFrameCount;
        public int EndFrameCount;
        public int PresentCount;
        public int DrawCount;
        public int DrawIndexedCount;
        public IRasterizerState LastRasterizerState;
        public IDepthStencilState LastDepthStencilState;
        public IBlendState LastBlendState;

        public void Initialize(IntPtr windowHandle, int width, int height, IFrameContext context) { }
        public void BeginFrame() => BeginFrameCount++;
        public void EndFrame() => EndFrameCount++;
        public void Present() => PresentCount++;

        public void SetRenderTarget(IRenderTarget target) { }
        public void SetViewport(int x, int y, int width, int height) { }
        public void ClearRenderTarget(IRenderTarget target, ColorHDR color) { }
        public void ClearDepthBuffer(float depth = 1.0f) { }

        public void Draw(IRenderBuffer vertexBuffer, IRenderShaderProgram shader, IRenderMaterial material)
        {
            DrawCount++;
        }

        public void DrawIndexed(IRenderBuffer vertexBuffer, IRenderBuffer indexBuffer, IRenderShaderProgram shader, IRenderMaterial material)
        {
            DrawIndexedCount++;
        }

        public void SetRasterizerState(IRasterizerState state)
        {
            LastRasterizerState = state;
        }
        public void SetRasterizerStateWith(RasterizerStateDescription description)
        {

        }

        public void SetDepthStencilState(IDepthStencilState state)
        {
            LastDepthStencilState = state;
        }

        public void SetDepthStencilStateWith(DepthStencilStateDescription description)
        {

        }

        public void SetBlendState(IBlendState state)
        {
            LastBlendState = state;
        }

        public void SetBlendStateWith(BlendStateDescription description)
        {

        }
    }
}