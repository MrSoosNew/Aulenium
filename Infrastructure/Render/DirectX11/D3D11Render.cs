using Core.Render;
using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Render.Frame;
using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;
using Core.Resources.Data.Geometries;
using Engine.Events;
using Infrastructure.Render.DirectX11.Data;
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
        private D3D11DrawBinderService pipelineBinder;
        private FrameContext frameContext;

        private IBufferFactory bufferFactory;
        private ITextureFactory textureFactory;
        private IMaterialFactory materialFactory;
        private IShaderProgramFactory shaderFactory;
        private IRenderStateFactory stateFactory;
        private ISamplerStateFactory samplerFactory;
        private IMeshFactory meshFactory;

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
                samplerFactory = device.SamplerFactory;

                frameContext = new FrameContext();

                stateService = new D3D11StateService(device.Context, stateFactory);
                textureService = new D3D11TextureService(device.Context);
                pipelineBinder = new D3D11DrawBinderService(device.Context, bufferFactory, samplerFactory);

                UpdateContextTargets();
                SetViewport(0, 0, width, height);
                SetColorAndDepthTarget(device.MainTarget, device.DepthTarget);
                ClearColorTarget(device.MainTarget, ColorHDR.Black);
                ClearDepthTarget(device.DepthTarget);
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
            textureService.SetColorAndDepthTarget(target, depthTarget);

            frameContext.MainTarget = textureService.CurrentTarget;
        }

        public void SetColorTargetOnly(ITexture target)
        {
            textureService.SetColorTargetOnly(target);

            frameContext.MainTarget = textureService.CurrentTarget;
        }

        public void SetDepthTargetOnly(ITexture depthTarget)
        {
            textureService.SetDepthTargetOnly(depthTarget);

            frameContext.MainTarget = null;
        }

        public void SetColorsAndDepthTargets(ITexture[] colorTargets, ITexture depthTarget)
        {
            textureService.SetColorsAndDepthTargets(colorTargets, depthTarget);

            frameContext.MainTarget = textureService.CurrentTarget;
        }

        public void SetViewport(int x, int y, int width, int height)
        {
            textureService.SetViewport(x, y, width, height);
        }

        public void ClearColorTarget(ITexture target, ColorHDR color)
        {
            textureService.ClearRenderTarget(target, color);
        }

        public void ClearRenderTargets(ITexture[] targets, ColorHDR color)
        {
            textureService.ClearRenderTargets(targets, color);
        }

        public void ClearDepthTarget(ITexture depthTarget, float depth = 1.0f)
        {
            textureService.ClearDepthBuffer(depthTarget, depth);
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
            if (!pipelineBinder.PrepareDraw(vertexBuffer, shader, material, out var dxShader, out _))
                return;

            pipelineBinder.BindVertexBuffer(vertexBuffer);
            device.Context.Draw((uint)vertexBuffer.Count, 0);

            dxShader.ResetState();
        }

        public void DrawIndexed(IBuffer vertexBuffer, IBuffer indexBuffer, IShaderProgram shader, IMaterial material, RenderPrimitiveTopology topology)
        {
            if (indexBuffer == null)
                return;

            if (!pipelineBinder.PrepareDraw(vertexBuffer, shader, material, out var dxShader, out _))
                return;

            pipelineBinder.BindVertexBuffer(vertexBuffer);
            pipelineBinder.BindIndexBuffer(indexBuffer);
            pipelineBinder.BindTopology(topology);

            device.Context.DrawIndexed((uint)indexBuffer.Count, 0, 0);

            dxShader.ResetState();
        }

        public void Resize(int width, int height)
        {
            textureService.ResetTracking();
            pipelineBinder.ResetTracking();

            device.Resize(width, height);
            UpdateContextTargets();
            SetViewport(0, 0, width, height);
            SetColorAndDepthTarget(device.MainTarget, device.DepthTarget);
        }

        public void Dispose()
        {
            stateService?.Dispose();
            textureService?.ResetTracking();
            pipelineBinder?.ResetTracking();

            device?.Dispose();
        }

        private void UpdateContextTargets()
        {
            frameContext.MainTarget = device.MainTarget;
            frameContext.DepthTarget = device.DepthTarget;
        }
    }
}