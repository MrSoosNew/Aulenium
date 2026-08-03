using Core.Resources.Data.Textures;
using Vortice.DXGI;

namespace Infrastructure.Render.DirectX11.Adapters
{
    public static class D3D11FormatAdapter
    {
        public static Format ToDxgiFormat(TextureFormat format)
        {
            return format switch
            {
                TextureFormat.Rgba32 => Format.R8G8B8A8_UNorm,
                TextureFormat.Bgra32 => Format.B8G8R8A8_UNorm,
                TextureFormat.Rgba16_Float => Format.R16G16B16A16_Float,
                TextureFormat.R8 => Format.R8_UNorm,
                TextureFormat.BC7 => Format.BC7_UNorm,
                TextureFormat.Depth24Stencil8 => Format.R24G8_Typeless,
                TextureFormat.Depth32Float => Format.R32_Typeless,
                _ => Format.R8G8B8A8_UNorm
            };
        }

        public static Format ToDxgiDsvFormat(TextureFormat format)
        {
            return format switch
            {
                TextureFormat.Depth24Stencil8 => Format.D24_UNorm_S8_UInt,
                TextureFormat.Depth32Float => Format.D32_Float,
                _ => Format.D24_UNorm_S8_UInt
            };
        }

        public static Format ToDxgiSrvFormat(TextureFormat format)
        {
            return format switch
            {
                TextureFormat.Depth24Stencil8 => Format.R24_UNorm_X8_Typeless,
                TextureFormat.Depth32Float => Format.R32_Float,
                _ => Format.R8G8B8A8_UNorm
            };
        }
    }
}