using Core.Render.Data.Textures;
using Infrastructure.Render.DirectX11.Adapters;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Infrastructure.Render.DirectX11.Data.Textures.Processors
{
    public static class D3D11Texture2DProcessor
    {
        public static ITexture Create(ID3D11Device device, in TextureDescription desc, byte[] initialPixels)
        {
            var (d3dTexture, isAutoMips, isDepth) = CreateResource(device, desc, initialPixels);

            ID3D11ShaderResourceView srv = null;
            ID3D11RenderTargetView[] rtvs = null;
            ID3D11DepthStencilView[] dsvs = null;

            if (desc.BindFlags.HasFlag(TextureBindFlags.ShaderResource) || isAutoMips)
            {
                srv = CreateSRV(device, d3dTexture, desc, isDepth);

                if (initialPixels != null && isAutoMips)
                    device.ImmediateContext.GenerateMips(srv);
            }

            if (desc.BindFlags.HasFlag(TextureBindFlags.RenderTarget) || (isAutoMips && !isDepth))
                rtvs = [device.CreateRenderTargetView(d3dTexture)];

            if (isDepth)
            {
                var dsvDesc = new DepthStencilViewDescription
                {
                    Format = D3D11FormatAdapter.ToDxgiDsvFormat(desc.Format),
                    ViewDimension = DepthStencilViewDimension.Texture2D,
                    Texture2D = new Texture2DDepthStencilView 
                    { 
                        MipSlice = 0 
                    }
                };
                dsvs = [device.CreateDepthStencilView(d3dTexture, dsvDesc)];
            }

            return new D3D11Texture(desc, d3dTexture, srv, rtvs, dsvs);
        }

        private static (ID3D11Texture2D, bool, bool) CreateResource(ID3D11Device device, in TextureDescription desc, byte[] initialPixels)
        {
            bool isDepth = desc.BindFlags.HasFlag(TextureBindFlags.DepthStencil);
            bool isAutoMips = desc.MipLevels == 0;

            var bindFlags = D3D11BindFlagsAdapter.ToD3D11BindFlags(desc.BindFlags);
            var miscFlags = ResourceOptionFlags.None;

            if (isAutoMips)
            {
                bindFlags |= BindFlags.ShaderResource;
                miscFlags |= ResourceOptionFlags.GenerateMips;

                if (!isDepth) 
                    bindFlags |= BindFlags.RenderTarget;
            }

            var texDesc = new Texture2DDescription
            {
                Width = (uint)desc.Size.Width,
                Height = (uint)desc.Size.Height,
                Format = D3D11FormatAdapter.ToDxgiFormat(desc.Format),
                ArraySize = 1,
                MipLevels = isAutoMips ? 0u : (uint)desc.MipLevels,
                BindFlags = bindFlags,
                Usage = ResourceUsage.Default,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = miscFlags,
                SampleDescription = new SampleDescription(1, 0)
            };

            ID3D11Texture2D texture;
            if (initialPixels == null || initialPixels.Length == 0)
                texture = device.CreateTexture2D(texDesc);
            else
            {
                uint rowPitch = D3D11FormatAdapter.CalculateRowPitch(desc.Format, desc.Size.Width);
                if (isAutoMips)
                {
                    texture = device.CreateTexture2D(texDesc);
                    device.ImmediateContext.UpdateSubresource(initialPixels, texture, 0, rowPitch, 0);
                }
                else
                {
                    unsafe
                    {
                        fixed (byte* p = initialPixels)
                        {
                            texture = device.CreateTexture2D(texDesc, new SubresourceData((IntPtr)p, rowPitch, 0));
                        }
                    }
                }
            }

            return (texture, isAutoMips, isDepth);
        }

        private static ID3D11ShaderResourceView CreateSRV(ID3D11Device device, ID3D11Texture2D texture, in TextureDescription desc, bool isDepth)
        {
            var srvDesc = new ShaderResourceViewDescription
            {
                Format = isDepth ? D3D11FormatAdapter.ToDxgiSrvFormat(desc.Format) : D3D11FormatAdapter.ToDxgiFormat(desc.Format),
                ViewDimension = ShaderResourceViewDimension.Texture2D,
                Texture2D = new Texture2DShaderResourceView
                {
                    MostDetailedMip = 0,
                    MipLevels = desc.MipLevels <= 0 ? unchecked((uint)-1) : (uint)desc.MipLevels
                }
            };

            return device.CreateShaderResourceView(texture, srvDesc);
        }
    }
}