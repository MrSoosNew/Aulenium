using Core.Render.Data.Textures;
using Infrastructure.Render.DirectX11.Adapters;
using Vortice.Direct3D;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Textures.Processors
{
    internal static class D3D11Texture1DProcessor
    {
        public static ITexture Create(ID3D11Device device, in TextureDescription desc, byte[] initialPixels)
        {
            bool isAutoMips = desc.MipLevels == 0;
            var dxgiFormat = D3D11FormatAdapter.ToDxgiFormat(desc.Format);
            var bindFlags = D3D11BindFlagsAdapter.ToD3D11BindFlags(desc.BindFlags);
            var miscFlags = ResourceOptionFlags.None;

            if (isAutoMips)
            {
                bindFlags |= BindFlags.ShaderResource | BindFlags.RenderTarget;
                miscFlags |= ResourceOptionFlags.GenerateMips;
            }

            var texDesc = new Texture1DDescription
            {
                Width = (uint)desc.Size.Width,
                MipLevels = isAutoMips ? 0u : (uint)desc.MipLevels,
                ArraySize = (uint)desc.ArraySize,
                Format = dxgiFormat,
                Usage = ResourceUsage.Default,
                BindFlags = bindFlags,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = miscFlags
            };

            ID3D11Texture1D d3dTexture = CreateResource(device, texDesc, desc, initialPixels);

            ID3D11ShaderResourceView srv = null;
            if (desc.BindFlags.HasFlag(TextureBindFlags.ShaderResource) || isAutoMips)
            {
                var srvDesc = new ShaderResourceViewDescription
                {
                    Format = dxgiFormat,
                    ViewDimension = desc.ArraySize > 1 ? ShaderResourceViewDimension.Texture1DArray : ShaderResourceViewDimension.Texture1D
                };

                uint srvMipLevels = desc.MipLevels <= 0 ? unchecked((uint)-1) : (uint)desc.MipLevels;

                if (desc.ArraySize > 1)
                {
                    srvDesc.Texture1DArray = new Texture1DArrayShaderResourceView
                    {
                        MostDetailedMip = 0,
                        MipLevels = srvMipLevels,
                        FirstArraySlice = 0,
                        ArraySize = (uint)desc.ArraySize
                    };
                }
                else
                {
                    srvDesc.Texture1D = new Texture1DShaderResourceView 
                    { 
                        MostDetailedMip = 0, 
                        MipLevels = srvMipLevels 
                    };
                }

                srv = device.CreateShaderResourceView(d3dTexture, srvDesc);
                if (initialPixels != null && isAutoMips)
                    device.ImmediateContext.GenerateMips(srv);
            }

            ID3D11RenderTargetView[] rtvs = null;
            if (desc.BindFlags.HasFlag(TextureBindFlags.RenderTarget) || isAutoMips)
            {
                rtvs = new ID3D11RenderTargetView[desc.ArraySize];
                for (int i = 0; i < desc.ArraySize; i++)
                {
                    var rtvDesc = new RenderTargetViewDescription
                    {
                        Format = dxgiFormat,
                        ViewDimension = desc.ArraySize > 1 ? RenderTargetViewDimension.Texture1DArray : RenderTargetViewDimension.Texture1D
                    };

                    if (desc.ArraySize > 1)
                    {
                        rtvDesc.Texture1DArray = new Texture1DArrayRenderTargetView 
                        { 
                            MipSlice = 0, 
                            FirstArraySlice = (uint)i, 
                            ArraySize = 1 
                        };
                    }
                    else
                    {
                        rtvDesc.Texture1D = new Texture1DRenderTargetView 
                        { 
                            MipSlice = 0 
                        };
                    }
                    rtvs[i] = device.CreateRenderTargetView(d3dTexture, rtvDesc);
                }
            }

            return new D3D11Texture(desc, d3dTexture, srv, rtvs, null);
        }

        private static ID3D11Texture1D CreateResource(ID3D11Device device, Texture1DDescription texDesc, in TextureDescription desc, byte[] initialPixels)
        {
            if (initialPixels == null || initialPixels.Length == 0)
                return device.CreateTexture1D(texDesc);

            uint rowPitch = D3D11FormatAdapter.CalculateRowPitch(desc.Format, desc.Size.Width);
            uint expectedSize = rowPitch * (uint)desc.ArraySize;

            if (initialPixels.Length < expectedSize)
                throw new ArgumentException($"Недостаточно данных для Texture1D. Ожидается {expectedSize}, получено {initialPixels.Length}.");

            var subresources = new SubresourceData[desc.ArraySize];
            unsafe
            {
                fixed (byte* p = initialPixels)
                {
                    for (int i = 0; i < desc.ArraySize; i++)
                        subresources[i] = new SubresourceData((IntPtr)(p + i * rowPitch), rowPitch, 0);
                }
            }
            return device.CreateTexture1D(texDesc, subresources);
        }
    }
}