using Core.Math.Color;
using Core.Render.Buffers;
using Core.Render.Device;
using Core.Render.Frame;
using Core.Render.Shaders;
using Core.Render.States.RenderStates;
using Core.Render.Textures;
using Core.Resource.Geometries;
using Core.Resource.Loaders;

namespace Core.Render
{
    public interface IRenderDevice : IDisposable
    {
        IFactoryContext FactoryContext { get; }
        int Width { get; }
        int Height { get; }
        ITexture MainTarget { get; }
        ITexture DepthTarget { get; }
        nint WindowHandle { get; }
        IRenderAdapter Adapter { get; }

        void Initialize(nint windowHandle, int width, int height, ITextLoader textLoader, IRenderAdapter adapter = null);
        void Resize(int width, int height);
        void SetWindowHandle(nint windowHandle, int width, int height);
        void SetVSync(bool value);
        bool GetVSync();
        IReadOnlyList<IRenderAdapter> GetValidAdapters();
    }

    public interface IFrameService
    {
        void BeginFrame();
        void EndFrame();
        void Present();
    }

    public interface IDrawService
    {
        void Draw(IBuffer vertexBuffer, IShaderProgram shader);
        void DrawIndexed(IBuffer vertexBuffer, IBuffer indexBuffer, IShaderProgram shader, RenderPrimitiveTopology topology);
    }

    public interface ITargetService
    {
        ITexture CurrentTarget { get; }
        ITexture CurrentDepthTarget { get; }

        void SetColorAndDepthTarget(ITexture target, ITexture depthTarget);
        void SetColorsAndDepthTargets(ITexture[] colorTargets, ITexture depthTarget);
        void SetColorTargetOnly(ITexture target);
        void SetDepthTargetOnly(ITexture depthTarget);
        void SetColorAndDepthTargetSlice(ITexture target, int colorSlice, ITexture depthTarget, int depthSlice);
        void SetColorTargetSliceOnly(ITexture target, int slice);
        void SetDepthTargetSliceOnly(ITexture depthTarget, int slice);

        void ClearColorTarget(ITexture target, ColorHDR color);
        void ClearColorTargets(ITexture[] targets, ColorHDR color);
        void ClearDepthTarget(ITexture depthTarget, float depth = 1.0f);
        void ClearColorTargetSlice(ITexture target, int slice, ColorHDR color);
        void ClearDepthTargetSlice(ITexture depthTarget, int slice, float depth = 1.0f);

        void SetViewport(int x, int y, int width, int height);
    }

    public interface IRenderStateService
    {
        void SetRasterizerState(RasterizerStateDescription description);
        void SetBlendState(BlendStateDescription description);
        void SetDepthStencilState(DepthStencilStateDescription description);

        void ResetRasterizerState();
        void ResetBlendState();
        void ResetDepthStencilState();
        void ResetRenderStates();
    }

    public interface IRender : IRenderDevice, IFrameService, IDrawService, ITargetService, IRenderStateService
    {

    }
}