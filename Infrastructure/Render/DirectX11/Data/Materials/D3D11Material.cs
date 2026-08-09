using Core.Render.Data.Materials;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Resources.Data.Materials;
using Infrastructure.Render.DirectX11.Data.Shaders;
using Infrastructure.Render.DirectX11.Data.Textures;
using Math.Color;

namespace Infrastructure.Render.DirectX11.Data.Materials
{
    public class D3D11Material(D3D11Texture albedo, D3D11Texture normal, D3D11ShaderProgram shader, MaterialData data) : IMaterial
    {
        public IShaderProgram ShaderProgram { get; } = shader;
        public ITexture AlbedoTexture { get; } = albedo;
        public ITexture NormalTexture { get; } = normal;

        public ColorHDR AlbedoColor { get; } = data.AlbedoColor;
        public float Metallic { get; } = data.Metallic;
        public float Roughness { get; } = data.Roughness;
        public float Emission { get; } = data.Emission;

        public void Dispose()
        {
            AlbedoTexture?.Dispose();
            NormalTexture?.Dispose();
        }
    }
}