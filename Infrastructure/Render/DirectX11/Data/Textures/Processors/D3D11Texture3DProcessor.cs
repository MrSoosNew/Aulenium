using Core.Render.Data.Textures;
using Infrastructure.Render.DirectX11.Adapters;
using Math.Utilities;
using Vortice.Direct3D;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Textures.Processors
{
    internal static class D3D11Texture3DProcessor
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

            int depth = (int)MathUtils.Max(1, desc.Depth);
            var texDesc = new Texture3DDescription
            {
                Width = (uint)desc.Size.Width,
                Height = (uint)desc.Size.Height,
                Depth = (uint)depth,
                MipLevels = isAutoMips ? 0u : (uint)desc.MipLevels,
                Format = dxgiFormat,
                Usage = ResourceUsage.Default,
                BindFlags = bindFlags,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = miscFlags
            };

            ID3D11Texture3D d3dTexture = CreateResource(device, texDesc, desc, initialPixels);

            ID3D11ShaderResourceView srv = null;
            if (desc.BindFlags.HasFlag(TextureBindFlags.ShaderResource) || isAutoMips)
            {
                uint srvMipLevels = desc.MipLevels <= 0 ? unchecked((uint)-1) : (uint)desc.MipLevels;
                var srvDesc = new ShaderResourceViewDescription
                {
                    Format = dxgiFormat,
                    ViewDimension = ShaderResourceViewDimension.Texture3D,
                    Texture3D = new Texture3DShaderResourceView 
                    { 
                        MostDetailedMip = 0, 
                        MipLevels = srvMipLevels 
                    }
                };
                srv = device.CreateShaderResourceView(d3dTexture, srvDesc);

                if (initialPixels != null && isAutoMips)
                    device.ImmediateContext.GenerateMips(srv);
            }

            ID3D11RenderTargetView[] rtvs = null;
            if (desc.BindFlags.HasFlag(TextureBindFlags.RenderTarget) || isAutoMips)
            {
                rtvs = new ID3D11RenderTargetView[depth];
                for (int i = 0; i < depth; i++)
                {
                    var rtvDesc = new RenderTargetViewDescription
                    {
                        Format = dxgiFormat,
                        ViewDimension = RenderTargetViewDimension.Texture3D,
                        Texture3D = new Texture3DRenderTargetView 
                        { 
                            MipSlice = 0, 
                            FirstWSlice = (uint)i, 
                            WSize = 1 
                        }
                    };
                    rtvs[i] = device.CreateRenderTargetView(d3dTexture, rtvDesc);
                }
            }

            return new D3D11Texture(desc, d3dTexture, srv, rtvs, null);
        }

        private static ID3D11Texture3D CreateResource(ID3D11Device device, Texture3DDescription texDesc, in TextureDescription desc, byte[] initialPixels)
        {
            if (initialPixels == null || initialPixels.Length == 0)
                return device.CreateTexture3D(texDesc);

            uint rowPitch = D3D11FormatAdapter.CalculateRowPitch(desc.Format, desc.Size.Width);
            uint slicePitch = rowPitch * (uint)desc.Size.Height;
            uint expectedSize = slicePitch * (uint)desc.Depth;

            if (initialPixels.Length < expectedSize)
                throw new ArgumentException($"Недостаточно данных для Texture3D. Ожидается {expectedSize}, получено {initialPixels.Length}.");

            unsafe
            {
                fixed (byte* p = initialPixels)
                {
                    var subresource = new SubresourceData((IntPtr)p, rowPitch, slicePitch);
                    return device.CreateTexture3D(texDesc, subresource);
                }
            }
        }
    }
}