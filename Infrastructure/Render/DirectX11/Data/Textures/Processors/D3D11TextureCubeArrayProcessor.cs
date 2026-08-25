using Core.Render.Data.Textures;
using Infrastructure.Render.DirectX11.Adapters;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Infrastructure.Render.DirectX11.Data.Textures.Processors
{
    public static class D3D11TextureCubeArrayProcessor
    {
        public static ITexture Create(ID3D11Device device, in TextureDescription desc, byte[] initialPixels)
        {
            if (desc.ArraySize % 6 != 0)
                throw new ArgumentException($"ArraySize для TextureCubeArray должен быть кратен 6. Получено: {desc.ArraySize}");

            bool isDepth = desc.BindFlags.HasFlag(TextureBindFlags.DepthStencil);
            bool isAutoMips = desc.MipLevels == 0;
            int totalFaces = desc.ArraySize;
            int cubeCount = totalFaces / 6;

            var dxgiFormat = D3D11FormatAdapter.ToDxgiFormat(desc.Format);
            var bindFlags = D3D11BindFlagsAdapter.ToD3D11BindFlags(desc.BindFlags);

            var miscFlags = ResourceOptionFlags.TextureCube;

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
                Format = dxgiFormat,
                ArraySize = (uint)totalFaces,
                MipLevels = isAutoMips ? 0u : (uint)desc.MipLevels,
                BindFlags = bindFlags,
                Usage = ResourceUsage.Default,
                CPUAccessFlags = CpuAccessFlags.None,
                MiscFlags = miscFlags,
                SampleDescription = new SampleDescription(1, 0)
            };

            ID3D11Texture2D d3dTexture = CreateD3DTextureResource(device, texDesc, desc, initialPixels);
            ID3D11ShaderResourceView srv = null;
            if (desc.BindFlags.HasFlag(TextureBindFlags.ShaderResource) || isAutoMips)
            {
                var srvFormat = isDepth
                    ? D3D11FormatAdapter.ToDxgiSrvFormat(desc.Format)
                    : dxgiFormat;

                uint srvMipLevels = desc.MipLevels <= 0 ? unchecked((uint)-1) : (uint)desc.MipLevels;

                var srvDesc = new ShaderResourceViewDescription
                {
                    Format = srvFormat,
                    ViewDimension = ShaderResourceViewDimension.TextureCubeArray,
                    TextureCubeArray = new TextureCubeArrayShaderResourceView
                    {
                        MostDetailedMip = 0,
                        MipLevels = srvMipLevels,
                        First2DArrayFace = 0,
                        NumCubes = (uint)cubeCount
                    }
                };

                srv = device.CreateShaderResourceView(d3dTexture, srvDesc);

                if (initialPixels != null && isAutoMips)
                    device.ImmediateContext.GenerateMips(srv);
            }

            ID3D11RenderTargetView[] rtvs = null;
            if (desc.BindFlags.HasFlag(TextureBindFlags.RenderTarget) || (isAutoMips && !isDepth))
            {
                rtvs = new ID3D11RenderTargetView[totalFaces];
                for (int i = 0; i < totalFaces; i++)
                {
                    var rtvDesc = new RenderTargetViewDescription
                    {
                        Format = dxgiFormat,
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

            ID3D11DepthStencilView[] dsvs = null;
            if (isDepth)
            {
                var dsvFormat = D3D11FormatAdapter.ToDxgiDsvFormat(desc.Format);
                dsvs = new ID3D11DepthStencilView[totalFaces];
                for (int i = 0; i < totalFaces; i++)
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

        private static ID3D11Texture2D CreateD3DTextureResource(ID3D11Device device, Texture2DDescription texDesc, in TextureDescription desc, byte[] initialPixels)
        {
            if (initialPixels == null || initialPixels.Length == 0)
                return device.CreateTexture2D(texDesc);

            uint rowPitch = D3D11FormatAdapter.CalculateRowPitch(desc.Format, desc.Size.Width);
            uint slicePitch = rowPitch * (uint)desc.Size.Height;
            uint expectedSize = slicePitch * (uint)desc.ArraySize;

            if (initialPixels.Length < expectedSize)
                throw new ArgumentException($"Недостаточно данных для инициализации TextureCubeArray. Ожидается {expectedSize} байт, получено {initialPixels.Length}.");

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

            return device.CreateTexture2D(texDesc, subresources);
        }
    }
}