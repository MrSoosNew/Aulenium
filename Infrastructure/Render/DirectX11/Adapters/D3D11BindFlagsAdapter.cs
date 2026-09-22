using Core.Render.Data.Textures;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Adapters
{
    public static class D3D11BindFlagsAdapter
    {
        public static BindFlags ToD3D11BindFlags(TextureBindFlags flags)
        {
            BindFlags result = BindFlags.None;

            if (flags.HasFlag(TextureBindFlags.ShaderResource)) 
                result |= BindFlags.ShaderResource;

            if (flags.HasFlag(TextureBindFlags.RenderTarget)) 
                result |= BindFlags.RenderTarget;

            if (flags.HasFlag(TextureBindFlags.DepthStencil)) 
                result |= BindFlags.DepthStencil;

            return result;
        }
    }
}