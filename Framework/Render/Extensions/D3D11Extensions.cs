using Infrastructure.Render.DirectX11;

namespace Framework.Render.Extensions
{
    public static class D3D11Extensions
    {
        public static RenderManagerBuilder UseDirectX11(this RenderManagerBuilder builder)
        {
            builder.UseRenderer(new D3D11Render());

            return builder;
        }
    }
}