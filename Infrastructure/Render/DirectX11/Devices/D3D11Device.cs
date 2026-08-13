using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;
using Core.Resources.Data.Textures;
using Engine.Events;
using Infrastructure.Render.DirectX11.Data.Buffers;
using Infrastructure.Render.DirectX11.Data.Materials;
using Infrastructure.Render.DirectX11.Data.Meshes;
using Infrastructure.Render.DirectX11.Data.Shaders;
using Infrastructure.Render.DirectX11.Data.Textures;
using Infrastructure.Render.DirectX11.States.RenderStates;
using Infrastructure.Render.DirectX11.States.SamplerStates;
using Math.Color;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Infrastructure.Render.DirectX11.Devices
{
    public class D3D11Device : IDisposable
    {
        private const FeatureLevel D3D11FeatureLevel = FeatureLevel.Level_11_0;

        private ID3D11Device device;
        private ID3D11DeviceContext deviceContext;
        private IDXGISwapChain1 swapChain;
        private D3D11Texture mainTarget;
        private D3D11Texture depthTarget;
        private int width, height;

        private readonly ITextureFactory textureFactory;
        private readonly IBufferFactory bufferFactory;
        private readonly IMaterialFactory materialFactory;
        private readonly IShaderProgramFactory shaderFactory;
        private readonly IMeshFactory meshFactory;
        private readonly ISamplerStateFactory samplerFactory;
        private readonly IRenderStateFactory stateFactory;
        private readonly IShaderCompiler compiler;

        public ITextureFactory TextureFactory => textureFactory;
        public IBufferFactory BufferFactory => bufferFactory;
        public IMaterialFactory MaterialFactory => materialFactory;
        public IShaderProgramFactory ShaderFactory => shaderFactory;
        public IMeshFactory MeshFactory => meshFactory;
        public ISamplerStateFactory SamplerFactory => samplerFactory;
        public IRenderStateFactory StateFactory => stateFactory;

        public ITexture MainTarget => mainTarget;
        public ITexture DepthTarget => depthTarget;
        public IDXGISwapChain1 SwapChain => swapChain;
        public ID3D11DeviceContext Context => deviceContext;
        public ID3D11Device Device => device;

        public D3D11Device(IntPtr windowHandle, int width, int height)
        {
            this.width = width;
            this.height = height;

            var adapter = SelectBestAdapter();
            if (adapter == null)
            {
                SystemEventService.Instance.Critical("Не найдено подходящих графических адаптеров", EventCategory.Rendering, "D3D11Device.ctor");
                throw new InvalidOperationException("Не найдено подходящих графических адаптеров");
            }

            CreateDevice(adapter);
            LogDeviceInfo(adapter);

            textureFactory = new D3D11TextureFactory(device);
            bufferFactory = new D3D11BufferFactory(device, deviceContext);
            compiler = new D3D11ShaderCompiler();
            shaderFactory = new D3D11ShaderProgramFactory(device, BufferFactory, compiler);
            materialFactory = new D3D11MaterialFactory();
            meshFactory = new D3D11MeshFactory();
            stateFactory = new D3D11StateFactory(device);
            samplerFactory = new D3D11SamplerFactory(device);

            swapChain = CreateSwapChain(windowHandle, width, height);
            CreateSystemTargets(width, height);
        }

        public void Resize(int width, int height)
        {
            if (width == this.width && height == this.height)
                return;

            this.width = width;
            this.height = height;

            DisposeSystemTargets();
            SwapChain.ResizeBuffers(2, (uint)width, (uint)height, Format.R8G8B8A8_UNorm, SwapChainFlags.None);
            CreateSystemTargets(width, height);
        }

        public void Dispose()
        {
            DisposeSystemTargets();
            SwapChain?.Dispose();
            Context?.Dispose();
            Device?.Dispose();
        }

        private void CreateSystemTargets(int width, int height)
        {
            mainTarget?.Dispose();
            depthTarget?.Dispose();

            using var backBuffer = swapChain.GetBuffer<ID3D11Texture2D>(0);
            var rtv = device.CreateRenderTargetView(backBuffer);

            var mainDesc = new TextureDescription(
                width, 
                height, 
                1, 
                1,
                TextureClearValue.ColorTarget(ColorHDR.Black), 
                TextureFormat.Rgba32, 
                TextureDimension.Texture2D, 
                TextureBindFlags.RenderTarget | TextureBindFlags.ShaderResource, 
                1);

            mainTarget = new D3D11Texture(mainDesc, rtv: rtv);

            var depthDesc = new TextureDescription(
                width,
                height,
                1,
                1,
                TextureClearValue.DepthTarget(1.0f),
                TextureFormat.Depth24Stencil8,
                TextureDimension.Texture2D,
                TextureBindFlags.DepthStencil | TextureBindFlags.ShaderResource,
                1);

            depthTarget = (D3D11Texture?)textureFactory.CreateTexture(depthDesc);
        }

        private void DisposeSystemTargets()
        {
            mainTarget?.Dispose();
            depthTarget?.Dispose();
        }

        private void CreateDevice(IDXGIAdapter1 adapter)
        {
            CreateDX11Device(adapter, [D3D11FeatureLevel], out device, out _, out deviceContext);

            if (Device == null || Context == null)
            {
                SystemEventService.Instance.Critical("Не удалось создать D3D11 устройство", EventCategory.Rendering, "D3D11Device.CreateDevice");
                throw new InvalidOperationException("D3D11 устройство не создано");
            }
        }

        private IDXGISwapChain1 CreateSwapChain(IntPtr windowHandle, int width, int height)
        {
            var desc = new SwapChainDescription1
            {
                Width = (uint)width,
                Height = (uint)height,
                Format = Format.R8G8B8A8_UNorm,
                SampleDescription = new SampleDescription(1, 0),
                BufferCount = 2,
                SwapEffect = SwapEffect.Discard,
                BufferUsage = Usage.RenderTargetOutput
            };

            using var factory = DXGI.CreateDXGIFactory1<IDXGIFactory2>();

            return factory.CreateSwapChainForHwnd(Device, windowHandle, desc);
        }

        private static IDXGIAdapter1 SelectBestAdapter()
        {
            using var factory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
            var adapters = new List<(IDXGIAdapter1 Adapter, AdapterDescription1 Desc, int Score)>();

            for (uint i = 0; ; i++)
            {
                var hr = factory.EnumAdapters1(i, out var adapter);
                if (hr.Failure || adapter == null)
                    break;

                var desc = adapter.Description1;

                if ((desc.Flags & AdapterFlags.Software) != 0 ||
                    (desc.Flags & AdapterFlags.Remote) != 0)
                {
                    adapter.Dispose();
                    continue;
                }

                var result = CreateDX11Device(adapter, [D3D11FeatureLevel], out var testDevice, out var featureLevel, out var deviceContext);

                if (!result.Success)
                {
                    adapter.Dispose();
                    continue;
                }
                testDevice.Dispose();

                int score = 0;
                bool isDiscrete = desc.DedicatedVideoMemory.Value > 0 && desc.DedicatedSystemMemory.Value == 0;
                
                if (isDiscrete) score += 10000;
                if (desc.VendorId == 0x10DE) score += 5000;
                if (desc.VendorId == 0x1002) score += 4000;
                if (desc.VendorId == 0x8086) score += 3000;

                score += (int)desc.DedicatedVideoMemory.Value / (1024 * 1024);

                adapters.Add((adapter, desc, score));
            }

            if (adapters.Count == 0) return null;

            adapters.Sort((a, b) => b.Score.CompareTo(a.Score));
            var (Adapter, Desc, Score) = adapters[0];

            for (int i = 1; i < adapters.Count; i++)
                adapters[i].Adapter.Dispose();

            return Adapter;
        }

        private static SharpGen.Runtime.Result CreateDX11Device(
            IDXGIAdapter1 adapter, 
            FeatureLevel[] featureLevels, 
            out ID3D11Device device, 
            out FeatureLevel featureLevel, 
            out ID3D11DeviceContext deviceContext)
        {
            return D3D11.D3D11CreateDevice(
                adapter, DriverType.Unknown,
                DeviceCreationFlags.None,
                featureLevels,
                out device, out featureLevel, out deviceContext);
        }

        private static void LogDeviceInfo(IDXGIAdapter1 adapter)
        {
            try
            {
                var desc = adapter.Description1;
                var vendorName = GetVendorName(desc.VendorId);
                var vramMb = (int)(desc.DedicatedVideoMemory.Value / (1024 * 1024));
                var vramGb = vramMb / 1024.0;
                var adapterType = desc.DedicatedVideoMemory > 0 && desc.DedicatedSystemMemory == 0 ? "Discrete" : "Integrated";

                SystemEventService.Instance.Message(
                    $"GPU: {desc.Description}, Vendor: {vendorName} (0x{desc.VendorId:X4}), " +
                    $"Type: {adapterType}, VRAM: {vramGb:F2} GB ({vramMb} MB), " +
                    $"DeviceId: 0x{desc.DeviceId:X4}",
                    EventCategory.Rendering,
                    "D3D11Device.ctor");
            }
            catch (Exception ex)
            {
                SystemEventService.Instance.Warning(
                    $"Не удалось получить информацию о GPU: {ex.Message}",
                    EventCategory.Rendering,
                    "D3D11Device.LogDeviceInfo");
            }
        }

        private static string GetVendorName(uint vendorId)
        {
            return vendorId switch
            {
                0x10DE => "NVIDIA",
                0x1002 => "AMD",
                0x8086 => "Intel",
                0x1414 => "Microsoft",
                _ => $"Unknown (0x{vendorId:X4})"
            };
        }
    }
}