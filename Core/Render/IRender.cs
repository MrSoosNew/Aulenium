using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.States.RenderStates;
using Core.Resources.Data.Geometries;
using Math.Color;

namespace Core.Render
{
    public interface IRender : IDisposable
    {
        public IBufferFactory BufferFactory { get; }
        public ITextureFactory TextureFactory { get; }
        public IMaterialFactory MaterialFactory { get; }
        public IShaderProgramFactory ShaderFactory { get; }
        public IMeshFactory MeshFactory { get; }
        public FrameContext FrameContext { get; }

        public void Initialize(IntPtr windowHandle, int width, int height);
        public void Resize(int width, int height);
        public void BeginFrame();
        public void EndFrame();
        public void Present(uint VSync);
        public void DrawIndexed(
            IBuffer vertexBuffer,
            IBuffer indexBuffer,
            IShaderProgram shader,
            IMaterial material,
            RenderPrimitiveTopology topology);
        public void Draw(
            IBuffer vertexBuffer,
            IShaderProgram shader,
            IMaterial material);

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