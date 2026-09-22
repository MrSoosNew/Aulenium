using Core.Host;
using Core.Math.Color;
using Core.Render.Buffers;
using Core.Render.Frame;
using Core.Render.Shaders;
using Core.Render.States.RenderStates;
using Core.Render.Textures;
using Core.Resource.Geometries;
using Core.Resource.Loaders;

namespace Core.Render
{
    public interface IRender : IDisposable
    {
        public IFactoryContext FactoryContext { get; }
        public FrameContext FrameContext { get; }

        public void Initialize(nint windowHandle, int width, int height, ITextLoader textLoader);
        public void Resize(int width, int height);

        public void BeginFrame();
        public void EndFrame();
        public void Present(bool vSyncEnable);

        public void DrawIndexed(
            IBuffer vertexBuffer,
            IBuffer indexBuffer,
            IShaderProgram shader,
            RenderPrimitiveTopology topology);
        public void Draw(IBuffer vertexBuffer, IShaderProgram shader);

        public void SetColorAndDepthTarget(ITexture target, ITexture depthTarget);
        public void SetColorsAndDepthTargets(ITexture[] colorTargets, ITexture depthTarget);
        public void SetColorTargetOnly(ITexture target);
        public void SetDepthTargetOnly(ITexture depthTarget);
        public void SetColorAndDepthTargetSlice(ITexture target, int colorSlice, ITexture depthTarget, int depthSlice);
        public void SetColorTargetSliceOnly(ITexture target, int slice);
        public void SetDepthTargetSliceOnly(ITexture depthTarget, int slice);

        public void ClearColorTarget(ITexture target, ColorHDR color);
        public void ClearColorTargets(ITexture[] targets, ColorHDR color);
        public void ClearDepthTarget(ITexture depthTarget, float depth = 1.0f);
        public void ClearColorTargetSlice(ITexture target, int slice, ColorHDR color);
        public void ClearDepthTargetSlice(ITexture depthTarget, int slice, float depth = 1.0f);

        public void SetViewport(int x, int y, int width, int height);

        public void SetRasterizerState(RasterizerStateDescription description);
        public void SetBlendState(BlendStateDescription description);
        public void SetDepthStencilState(DepthStencilStateDescription description);

        public void ResetRasterizerState();
        public void ResetBlendState();
        public void ResetDepthStencilState();
        public void ResetRenderStates();
    }
}