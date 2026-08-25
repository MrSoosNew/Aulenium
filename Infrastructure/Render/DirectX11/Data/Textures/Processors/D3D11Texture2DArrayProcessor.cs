using Core.Render.Data.Textures;
using Infrastructure.Render.DirectX11.Adapters;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Infrastructure.Render.DirectX11.Data.Textures.Processors
{
    internal static class D3D11Texture2DArrayProcessor
    {
        public static ITexture Create(ID3D11Device device, in TextureDescription desc, byte[] initialPixels)
        {
            var (texDesc, d3dTexture, isAutoMips, isDepth) = CreateResource(device, desc, initialPixels);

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
            {
                rtvs = new ID3D11RenderTargetView[desc.ArraySize];
                for (int i = 0; i < desc.ArraySize; i++)
                {
                    var rtvDesc = new RenderTargetViewDescription
                    {
                        Format = texDesc.Format,
                        ViewDimension = RenderTargetViewDimension.Texture2DArray,
                        Texture2DArray = new Texture2DArrayRenderTargetView
                        {
                            MipSlice = 0,
                            FirstArraySlice = (uint)i,
                            ArraySize = 1
                        }
                    };
                    rtvs[i] = device.CreateRenderTargetView(d3dTexture, rtvDesc);
                }
            }

            if (isDepth)
            {
                var dsvFormat = D3D11FormatAdapter.ToDxgiDsvFormat(desc.Format);
                dsvs = new ID3D11DepthStencilView[desc.ArraySize];
                for (int i = 0; i < desc.ArraySize; i++)
                {
                    var dsvDesc = new DepthStencilViewDescription
                    {
                        Format = dsvFormat,
                        ViewDimension = DepthStencilViewDimension.Texture2DArray,
                        Texture2DArray = new Texture2DArrayDepthStencilView
                        {
                            MipSlice = 0,
                            FirstArraySlice = (uint)i,
                            ArraySize = 1
                        }
                    };
                    dsvs[i] = device.CreateDepthStencilView(d3dTexture, dsvDesc);
                }
            }

            return new D3D11Texture(desc, d3dTexture, srv, rtvs, dsvs);
        }

        private static (Texture2DDescription, ID3D11Texture2D, bool, bool) CreateResource(ID3D11Device device, in TextureDescription desc, byte[] initialPixels)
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
                ArraySize = (uint)desc.ArraySize,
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
                uint slicePitch = rowPitch * (uint)desc.Size.Height;

                uint expectedSize = slicePitch * (uint)desc.ArraySize;
                if (initialPixels.Length < expectedSize)
                    throw new ArgumentException($"Недостаточно данных для инициализации Texture2DArray. Ожидается {expectedSize} байт, получено {initialPixels.Length}.");


                var subresources = new SubresourceData[desc.ArraySize];

                unsafe
                {
                    fixed (byte* p = initialPixels)
                    {
                        for (int i = 0; i < desc.ArraySize; i++)
                        {
                            IntPtr dataPointer = (IntPtr)(p + i * slicePitch);
                            subresources[i] = new SubresourceData(dataPointer, rowPitch, slicePitch);
                        }
                    }
                }

                texture = device.CreateTexture2D(texDesc, subresources);
            }

            return (texDesc, texture, isAutoMips, isDepth);
        }

        private static ID3D11ShaderResourceView CreateSRV(ID3D11Device device, ID3D11Texture2D texture, in TextureDescription desc, bool isDepth)
        {
            var srvDesc = new ShaderResourceViewDescription
            {
                Format = isDepth ? D3D11FormatAdapter.ToDxgiSrvFormat(desc.Format) : D3D11FormatAdapter.ToDxgiFormat(desc.Format),
                ViewDimension = ShaderResourceViewDimension.Texture2DArray,
                Texture2DArray = new Texture2DArrayShaderResourceView
                {
                    MostDetailedMip = 0,
                    MipLevels = desc.MipLevels <= 0 ? unchecked((uint)-1) : (uint)desc.MipLevels,
                    FirstArraySlice = 0,
                    ArraySize = (uint)desc.ArraySize
                }
            };

            return device.CreateShaderResourceView(texture, srvDesc);
        }
    }
}