using Core.Resources.Data.Shaders;

namespace Infrastructure.Render.DirectX11.Adapters
{
    public static class D3D11ShaderTypeAdapter
    {
        public static string GetShaderProfile(ShaderType type)
        {
            return type switch
            {
                ShaderType.Vertex => "vs_5_0",
                ShaderType.Pixel => "ps_5_0",
                ShaderType.Geometry => "gs_5_0",
                ShaderType.Hull => "hs_5_0",
                ShaderType.Domain => "ds_5_0",
                ShaderType.Compute => "cs_5_0",
                _ => "vs_5_0"
            };
        }
    }
}