using Core.Render.Data.Textures;
using Core.Render.Factories;
using Core.Resources.Data.Textures;
using Infrastructure.Render.DirectX11.Adapters;
using Infrastructure.Render.DirectX11.Data.Textures;
using Math.Color;
using Vortice;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Infrastructure.Render.DirectX11.Factories
{
    public class D3D11TextureFactory : ITextureFactory
    {
        private readonly ID3D11Device device;

        public D3D11TextureFactory(ID3D11Device device)
        {
            this.device = device ?? throw new ArgumentNullException(nameof(device));
        }

        public ITexture CreateTexture(TextureData data)
        {
            var dxgiFormat = D3D11FormatAdapter.ToDxgiFormat(data.Format);
            var desc = CreateTextureDescription((uint)data.Width, (uint)data.Height, dxgiFormat);

            using var stream = new DataStream(data.Pixels.Length, true, true);
            stream.WriteRange(data.Pixels);
            stream.Position = 0;

            using var tex = device.CreateTexture2D(desc, new SubresourceData(stream.BasePointer, (uint)data.Width * 4, 0));
            var srv = device.CreateShaderResourceView(tex);

            return new D3D11Texture(data.Width, data.Height, srv);
        }

        public ITexture CreateSolidColorTexture(Color32 color)
        {
            unsafe
            {
                var desc = CreateTextureDescription(1, 1, Format.R8G8B8A8_UNorm, BindFlags.ShaderResource, ResourceUsage.Immutable);
                var initData = new SubresourceData((IntPtr)(&color), (uint)sizeof(Color32), 0);

                using var texture2D = device.CreateTexture2D(desc, initData);
                var srv = device.CreateShaderResourceView(texture2D);

                return new D3D11Texture(1, 1, srv);
            }
        }

        public ITarget CreateRenderTarget(int width, int height, TextureFormat format = TextureFormat.Rgba32)
        {
            var dxgiFormat = D3D11FormatAdapter.ToDxgiFormat(format);
            var desc = CreateTextureDescription((uint)width, (uint)height, dxgiFormat, BindFlags.RenderTarget | BindFlags.ShaderResource);

            using var tex = device.CreateTexture2D(desc);
            var rtv = device.CreateRenderTargetView(tex);
            var srv = device.CreateShaderResourceView(tex);

            return new D3D11Target(width, height, format, rtv, null, srv);
        }

        public ITarget CreateDepthTarget(int width, int height, TextureFormat format = TextureFormat.Depth24Stencil8)
        {
            var typelessFormat = D3D11FormatAdapter.ToDxgiFormat(format);
            var dsvFormat = D3D11FormatAdapter.ToDxgiDsvFormat(format);
            var srvFormat = D3D11FormatAdapter.ToDxgiSrvFormat(format);

            var desc = CreateTextureDescription(
                (uint)width,
                (uint)height,
                typelessFormat,
                BindFlags.DepthStencil | BindFlags.ShaderResource
            );

            using var depthTexture = device.CreateTexture2D(desc);

            var dsvDesc = new DepthStencilViewDescription
            {
                Format = dsvFormat,
                ViewDimension = DepthStencilViewDimension.Texture2D,
                Texture2D = new Texture2DDepthStencilView
                {
                    MipSlice = 0
                }
            };
            var dsv = device.CreateDepthStencilView(depthTexture, dsvDesc);

            var srvDesc = new ShaderResourceViewDescription
            {
                Format = srvFormat,
                ViewDimension = ShaderResourceViewDimension.Texture2D,
                Texture2D = new Texture2DShaderResourceView
                {
                    MostDetailedMip = 0,
                    MipLevels = 1
                }
            };
            var srv = device.CreateShaderResourceView(depthTexture, srvDesc);

            return new D3D11Target(width, height, format, dsv: dsv, srv: srv);
        }

        private static Texture2DDescription CreateTextureDescription(
            uint width,
            uint height,
            Format format = Format.R8G8B8A8_UNorm,
            BindFlags bindFlags = BindFlags.ShaderResource,
            ResourceUsage usage = ResourceUsage.Default,
            CpuAccessFlags cpuAccessFlags = CpuAccessFlags.None,
            ResourceOptionFlags miscFlags = ResourceOptionFlags.None)
        {
            return new Texture2DDescription
            {
                Width = width,
                Height = height,
                Format = format,
                ArraySize = 1,
                MipLevels = 1,
                BindFlags = bindFlags,
                Usage = usage,
                CPUAccessFlags = cpuAccessFlags,
                MiscFlags = miscFlags,
                SampleDescription = new SampleDescription(1, 0)
            };
        }
    }
}