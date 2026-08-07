using Core.Render.Data.Textures;
using Core.Resources.Data.Textures;
using Infrastructure.Render.DirectX11.Adapters;
using Math.Color;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Infrastructure.Render.DirectX11.Data.Textures
{
    public class D3D11TextureFactory : ITextureFactory
    {
        private readonly ID3D11Device device;

        public D3D11TextureFactory(ID3D11Device device)
        {
            this.device = device ?? throw new ArgumentNullException(nameof(device));
        }

        public ITexture CreateTexture(in TextureDescription desc, byte[] initialPixels = null)
        {
            if (desc.Width <= 0 || desc.Height <= 0)
            {
                throw new ArgumentException(
                    $"[D3D11TextureFactory] Размеры текстуры должны быть больше нуля ({desc.Width}x{desc.Height}).");
            }

            bool isDepth = desc.BindFlags.HasFlag(TextureBindFlags.DepthStencil);
            bool isAutoMips = desc.MipLevels == 0;

            Format dxgiFormat = D3D11FormatAdapter.ToDxgiFormat(desc.Format);

            var bindFlags = D3D11BindFlagsAdapter.ToD3D11BindFlags(desc.BindFlags);
            var miscFlags = ResourceOptionFlags.None;

            if (isAutoMips)
            {
                bindFlags |= BindFlags.RenderTarget | BindFlags.ShaderResource;
                miscFlags |= ResourceOptionFlags.GenerateMips;
            }

            uint mipLevels = isAutoMips ? 0u : (uint)desc.MipLevels;

            var texDesc = new Texture2DDescription
            {
                Width = (uint)desc.Width,
                Height = (uint)desc.Height,
                Format = dxgiFormat,
                ArraySize = 1,
                MipLevels = mipLevels,
                BindFlags = bindFlags,
                Usage = ResourceUsage.Default,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = miscFlags,
                SampleDescription = new SampleDescription(1, 0)
            };

            ID3D11Texture2D d3dTexture = CreateD3DTextureResource(texDesc, desc, initialPixels, isAutoMips);

            ID3D11ShaderResourceView srv = null;
            ID3D11RenderTargetView rtv = null;
            ID3D11DepthStencilView dsv = null;

            // SRV
            if (desc.BindFlags.HasFlag(TextureBindFlags.ShaderResource))
            {
                srv = CreateSRV(d3dTexture, desc, isDepth);

                if (initialPixels != null && isAutoMips)
                    device.ImmediateContext.GenerateMips(srv);
            }

            // RTV
            if (desc.BindFlags.HasFlag(TextureBindFlags.RenderTarget))
                rtv = device.CreateRenderTargetView(d3dTexture);

            // DSV
            if (isDepth)
            {
                var dsvFormat = D3D11FormatAdapter.ToDxgiDsvFormat(desc.Format);
                var dsvDesc = new DepthStencilViewDescription
                {
                    Format = dsvFormat,
                    ViewDimension = DepthStencilViewDimension.Texture2D,
                    Texture2D = new Texture2DDepthStencilView { MipSlice = 0 }
                };
                dsv = device.CreateDepthStencilView(d3dTexture, dsvDesc);
            }

            return new D3D11Texture(desc, srv, rtv, dsv);
        }

        public ITexture CreateSolidColorTexture(Color32 color)
        {
            var desc = new TextureDescription(
                Width: 1,
                Height: 1,
                Format: TextureFormat.Rgba32,
                BindFlags: TextureBindFlags.ShaderResource,
                MipLevels: 1
            );

            var pixels = new byte[] { color.R, color.G, color.B, color.A };

            return CreateTexture(desc, pixels);
        }

        private ID3D11Texture2D CreateD3DTextureResource(Texture2DDescription texDesc, in TextureDescription desc, byte[] initialPixels, bool isAutoMips)
        {
            // Пустая текстура
            if (initialPixels == null || initialPixels.Length == 0)
                return device.CreateTexture2D(texDesc);

            uint rowPitch = D3D11FormatAdapter.CalculateRowPitch(desc.Format, desc.Width);

            // Текстура с авто-мипами
            if (isAutoMips)
            {
                var texture = device.CreateTexture2D(texDesc);
                device.ImmediateContext.UpdateSubresource(initialPixels, texture, 0, rowPitch, 0);

                return texture;
            }

            // Текстура без генерации мипов
            unsafe
            {
                fixed (byte* p = initialPixels)
                {
                    var subresource = new SubresourceData((IntPtr)p, rowPitch, 0);

                    return device.CreateTexture2D(texDesc, subresource);
                }
            }
        }

        private ID3D11ShaderResourceView CreateSRV(ID3D11Texture2D texture, in TextureDescription desc, bool isDepth)
        {
            var srvFormat = isDepth
                ? D3D11FormatAdapter.ToDxgiSrvFormat(desc.Format)
                : D3D11FormatAdapter.ToDxgiFormat(desc.Format);

            uint srvMipLevels = desc.MipLevels <= 0 ? unchecked((uint)-1) : (uint)desc.MipLevels;

            var srvDesc = new ShaderResourceViewDescription
            {
                Format = srvFormat,
                ViewDimension = ShaderResourceViewDimension.Texture2D,
                Texture2D = new Texture2DShaderResourceView
                {
                    MostDetailedMip = 0,
                    MipLevels = srvMipLevels
                }
            };

            return device.CreateShaderResourceView(texture, srvDesc);
        }
    }
}