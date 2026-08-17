using Core.Render;
using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.States.RenderStates;
using Core.Resources.Data.Geometries;
using Engine.Events;
using Infrastructure.Render.DirectX11.Data;
using Infrastructure.Render.DirectX11.Data.Buffers;
using Infrastructure.Render.DirectX11.Data.Materials;
using Infrastructure.Render.DirectX11.Data.Meshes;
using Infrastructure.Render.DirectX11.Data.Shaders;
using Infrastructure.Render.DirectX11.Data.Textures;
using Infrastructure.Render.DirectX11.Devices;
using Infrastructure.Render.DirectX11.States.RenderStates;
using Math.Color;

namespace Infrastructure.Render.DirectX11
{
    public class D3D11Render : IRender
    {
        private D3D11Device device;
        private D3D11StateService stateService;
        private D3D11TextureService textureService;
        private D3D11DrawBinderService pipelineBinderService;
        private FrameContext frameContext;

        private D3D11BufferFactory bufferFactory;
        private D3D11TextureFactory textureFactory;
        private D3D11MaterialFactory materialFactory;
        private D3D11ShaderProgramFactory shaderFactory;
        private D3D11RenderStateFactory stateFactory;
        private D3D11MeshFactory meshFactory;

        public IBufferFactory BufferFactory => bufferFactory;
        public ITextureFactory TextureFactory => textureFactory;
        public IMaterialFactory MaterialFactory => materialFactory;
        public IShaderProgramFactory ShaderFactory => shaderFactory;
        public IMeshFactory MeshFactory => meshFactory;
        public FrameContext FrameContext => frameContext;

        public void Initialize(IntPtr windowHandle, int width, int height)
        {
            if (windowHandle == IntPtr.Zero)
                throw new ArgumentException("windowHandle не может быть IntPtr.Zero", nameof(windowHandle));
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Ширина и высота должны быть больше 0");

            try
            {
                SystemEventService.Instance.Message($"Инициализация D3D11 {width}x{height}", EventCategory.Rendering, "D3D11Renderer.Initialize");

                device = new D3D11Device(windowHandle, width, height);

                bufferFactory = device.BufferFactory;
                textureFactory = device.TextureFactory;
                shaderFactory = device.ShaderFactory;
                materialFactory = device.MaterialFactory;
                meshFactory = device.MeshFactory;
                stateFactory = device.StateFactory;

                frameContext = new FrameContext();

                stateService = new D3D11StateService(device.Context, stateFactory);
                textureService = new D3D11TextureService(device.Context);
                pipelineBinderService = new D3D11DrawBinderService(device.Context, device.BufferFactory, device.SamplerFactory);

                UpdateContextTargets();
                SetViewport(0, 0, width, height);
                SetColorAndDepthTargetSlice(device.MainTarget, 0, device.DepthTarget, 0);
                ClearColorTargetSlice(device.MainTarget, 0, ColorHDR.Black);
                ClearDepthTargetSlice(device.DepthTarget, 0, 1);
            }
            catch (Exception ex)
            {
                SystemEventService.Instance.Critical($"Ошибка инициализации D3D11: {ex.Message}\n{ex.StackTrace}", EventCategory.Rendering, "D3D11Renderer.Initialize");
                throw;
            }
        }

        public void BeginFrame() { }
        public void EndFrame() { }

        public void Present(uint VSync)
        {
            device.SwapChain.Present(VSync, Vortice.DXGI.PresentFlags.None);
        }

        public void SetColorAndDepthTarget(ITexture target, ITexture depthTarget)
        {
            SetColorAndDepthTargetSlice(target, 0, depthTarget, 0);
        }

        public void SetColorAndDepthTargetSlice(ITexture target, int colorSlice, ITexture depthTarget, int depthSlice)
        {
            textureService.SetColorAndDepthTargetSlice((D3D11Texture)target, colorSlice, (D3D11Texture)depthTarget, depthSlice);
            frameContext.MainTarget = textureService.CurrentTarget;
            frameContext.DepthTarget = depthTarget;
        }

        public void SetColorTargetOnly(ITexture target)
        {
            SetColorTargetSliceOnly(target, 0);
        }

        public void SetColorTargetSliceOnly(ITexture target, int slice)
        {
            textureService.SetColorTargetSliceOnly((D3D11Texture)target, slice);
            frameContext.MainTarget = textureService.CurrentTarget;
        }

        public void SetDepthTargetOnly(ITexture depthTarget)
        {
            SetDepthTargetSliceOnly(depthTarget, 0);
        }

        public void SetDepthTargetSliceOnly(ITexture depthTarget, int slice)
        {
            textureService.SetDepthTargetSliceOnly((D3D11Texture)depthTarget, slice);
            frameContext.MainTarget = null;
            frameContext.DepthTarget = depthTarget;
        }

        public void SetColorsAndDepthTargets(ITexture[] colorTargets, ITexture depthTarget)
        {
            var dxColorTargets = new D3D11Texture[colorTargets.Length];
            for (int i = 0; i < colorTargets.Length; i++)
                dxColorTargets[i] = (D3D11Texture)colorTargets[i];

            textureService.SetColorsAndDepthTargets(dxColorTargets, (D3D11Texture)depthTarget);
            frameContext.MainTarget = textureService.CurrentTarget;
            frameContext.DepthTarget = depthTarget;
        }

        public void ClearColorTarget(ITexture target, ColorHDR color)
        {
            textureService.ClearRenderTarget((D3D11Texture)target, color);
        }

        public void ClearColorTargetSlice(ITexture target, int slice, ColorHDR color)
        {
            textureService.ClearRenderTargetSlice((D3D11Texture)target, slice, color);
        }

        public void ClearColorTargets(ITexture[] targets, ColorHDR color)
        {
            var dxTargets = new D3D11Texture[targets.Length];
            for (int i = 0; i < targets.Length; i++)
                dxTargets[i] = (D3D11Texture)targets[i];

            textureService.ClearRenderTargets(dxTargets, color);
        }

        public void ClearDepthTarget(ITexture depthTarget, float depth = 1.0f)
        {
            textureService.ClearDepthBuffer((D3D11Texture)depthTarget, depth);
        }

        public void ClearDepthTargetSlice(ITexture depthTarget, int slice, float depth = 1.0f)
        {
            textureService.ClearDepthBufferSlice((D3D11Texture)depthTarget, slice, depth);
        }

        public void SetViewport(int x, int y, int width, int height)
        {
            textureService.SetViewport(x, y, width, height);
        }

        public void SetRasterizerState(RasterizerStateDescription description)
        {
            stateService.SetRasterizerState(description);
        }

        public void SetDepthStencilState(DepthStencilStateDescription description)
        {
            stateService.SetDepthStencilState(description);
        }

        public void SetBlendState(BlendStateDescription description)
        {
            stateService.SetBlendState(description);
        }

        public void ResetRasterizerState()
        {
            stateService.ResetRasterizerState();
        }

        public void ResetDepthStencilState()
        {
            stateService.ResetDepthStencilState();
        }

        public void ResetBlendState()
        {
            stateService.ResetBlendState();
        }

        public void ResetRenderStates()
        {
            ResetRasterizerState();
            ResetDepthStencilState();
            ResetBlendState();
        }

        public void Draw(IBuffer vertexBuffer, IShaderProgram shader, IMaterial material)
        {
            if (!pipelineBinderService.PrepareDraw((D3D11Buffer)vertexBuffer, (D3D11ShaderProgram)shader, (D3D11Material)material))
                return;

            pipelineBinderService.BindVertexBuffer((D3D11Buffer)vertexBuffer);
            device.Context.Draw((uint)vertexBuffer.Count, 0);
        }

        public void DrawIndexed(IBuffer vertexBuffer, IBuffer indexBuffer, IShaderProgram shader, IMaterial material, RenderPrimitiveTopology topology)
        {
            if (!pipelineBinderService.PrepareDraw((D3D11Buffer)vertexBuffer, (D3D11ShaderProgram)shader, (D3D11Material)material))
                return;

            pipelineBinderService.BindVertexBuffer((D3D11Buffer)vertexBuffer);
            pipelineBinderService.BindIndexBuffer((D3D11Buffer)indexBuffer);
            pipelineBinderService.BindTopology(topology);

            device.Context.DrawIndexed((uint)indexBuffer.Count, 0, 0);
        }

        public void Resize(int width, int height)
        {
            textureService.ResetTracking();
            pipelineBinderService.ResetTracking();

            device.Resize(width, height);
            UpdateContextTargets();
            SetViewport(0, 0, width, height);
            SetColorAndDepthTargetSlice(device.MainTarget, 0, device.DepthTarget, 0);
        }

        public void Dispose()
        {
            stateService?.Dispose();
            textureService?.ResetTracking();
            pipelineBinderService?.ResetTracking();

            device?.Dispose();
        }

        private void UpdateContextTargets()
        {
            frameContext.MainTarget = device.MainTarget;
            frameContext.DepthTarget = device.DepthTarget;
        }
    }
}