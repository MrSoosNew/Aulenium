using Core.Render;
using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Render.Factories;
using Core.Render.Frame;
using Core.Render.States;
using Core.Resources.Factories;
using Engine.Events;
using Infrastructure.Render.DirectX11.Data.Shaders;
using Infrastructure.Render.DirectX11.Data.Textures;
using Infrastructure.Render.DirectX11.Devices;
using Infrastructure.Render.DirectX11.Factories;
using Infrastructure.Render.DirectX11.Pipelines;
using Infrastructure.Render.DirectX11.States;
using Math.Color;

namespace Infrastructure.Render.DirectX11
{
    public class D3D11Render : IRender
    {
        private D3D11Device device;
        private D3D11StateService stateService;
        private D3D11TargetService renderTargetService;
        private D3D11DrawBinderService pipelineBinder;
        private FrameContext frameContext;

        private IBufferFactory bufferFactory;
        private ITextureFactory textureFactory;
        private IMaterialFactory materialFactory;
        private IShaderFactory shaderFactory;
        private IMeshFactory meshFactory;

        public IBufferFactory BufferFactory => bufferFactory;
        public ITextureFactory TextureFactory => textureFactory;
        public IMaterialFactory MaterialFactory => materialFactory;
        public IShaderFactory ShaderFactory => shaderFactory;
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

                frameContext = new FrameContext();

                stateService = new D3D11StateService(device.Context, new D3D11StateFactory(device.Device));
                renderTargetService = new D3D11TargetService(device.Context);
                pipelineBinder = new D3D11DrawBinderService(device.Context, bufferFactory);

                UpdateContextTargets();
                SetViewport(0, 0, width, height);
                SetRenderTarget(device.MainTarget);
                ClearRenderTarget(device.MainTarget, ColorHDR.Black);
                ClearDepthBuffer(device.DepthTarget);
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

        public void SetRenderTarget(ITarget target)
        {
            SetRenderTarget(target, device.DepthTarget);
        }

        public void SetRenderTarget(ITarget target, ITarget depthTarget = null)
        {
            var effectiveTarget = target ?? device.MainTarget;
            renderTargetService.SetRenderTarget(effectiveTarget, depthTarget);
            frameContext.MainTarget = renderTargetService.CurrentTarget;
        }

        public void SetRenderTargets(ITarget[] colorTargets, ITarget depthTarget)
        {
            renderTargetService.SetRenderTargets(colorTargets, depthTarget);
        }

        public void SetViewport(int x, int y, int width, int height)
        {
            renderTargetService.SetViewport(x, y, width, height);
        }

        public void ClearRenderTarget(ITarget target, ColorHDR color)
        {
            renderTargetService.ClearRenderTarget(target ?? device.MainTarget, color);
        }

        public void ClearRenderTargets(ITarget[] targets, ColorHDR color)
        {
            renderTargetService.ClearRenderTargets(targets, color);
        }

        public void ClearDepthBuffer(ITarget depthTarget, float depth = 1.0f)
        {
            renderTargetService.ClearDepthBuffer(depthTarget, depth);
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

        public void Draw(IBuffer vertexBuffer, IShaderProgram shader, IMaterial material)
        {
            if (!pipelineBinder.PrepareDraw(vertexBuffer, shader, material, out var dxShader, out _))
                return;

            pipelineBinder.BindVertexBuffer(vertexBuffer);
            device.Context.Draw((uint)vertexBuffer.Count, 0);

            dxShader.ResetState();
        }

        public void DrawIndexed(IBuffer vertexBuffer, IBuffer indexBuffer, IShaderProgram shader, IMaterial material)
        {
            if (indexBuffer == null)
                return;

            if (!pipelineBinder.PrepareDraw(vertexBuffer, shader, material, out var dxShader, out _))
                return;

            pipelineBinder.BindVertexBuffer(vertexBuffer);
            pipelineBinder.BindIndexBuffer(indexBuffer);
            device.Context.DrawIndexed((uint)indexBuffer.Count, 0, 0);

            dxShader.ResetState();
        }

        public void Resize(int width, int height)
        {
            renderTargetService.ResetTracking();
            pipelineBinder.ResetTracking();

            device.Resize(width, height);
            UpdateContextTargets();
            SetViewport(0, 0, width, height);
            SetRenderTarget(device.MainTarget);
        }

        public void Dispose()
        {
            stateService?.Dispose();
            renderTargetService?.ResetTracking();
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