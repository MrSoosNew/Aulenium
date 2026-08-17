using Core.Render.Data.Textures;
using Infrastructure.Render.DirectX11.Adapters;
using Math.Utilities;
using Vortice.Direct3D;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Textures.Creators
{
    internal static class D3D11Texture3DCreator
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

            uint mipLevels = isAutoMips ? 0u : (uint)desc.MipLevels;
            int depth = (int)MathUtils.Max(1, desc.Depth);

            var texDesc = new Texture3DDescription
            {
                Width = (uint)desc.Width,
                Height = (uint)desc.Height,
                Depth = (uint)depth,
                MipLevels = mipLevels,
                Format = dxgiFormat,
                Usage = ResourceUsage.Default,
                BindFlags = bindFlags,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = miscFlags
            };

            ID3D11Texture3D d3dTexture = CreateResource(device, texDesc, desc, initialPixels, isAutoMips);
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

        private static ID3D11Texture3D CreateResource(
            ID3D11Device device, Texture3DDescription texDesc, in TextureDescription desc, byte[] initialPixels, bool isAutoMips)
        {
            if (initialPixels == null || initialPixels.Length == 0)
                return device.CreateTexture3D(texDesc);

            uint rowPitch = D3D11FormatAdapter.CalculateRowPitch(desc.Format, desc.Width);
            uint slicePitch = rowPitch * (uint)desc.Height;

            if (isAutoMips)
            {
                var texture = device.CreateTexture3D(texDesc);
                device.ImmediateContext.UpdateSubresource(initialPixels, texture, 0, rowPitch, slicePitch);
                return texture;
            }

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