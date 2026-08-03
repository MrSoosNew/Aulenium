using Core.Render.Data.Materials;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Resources.Data.Materials;
using Infrastructure.Render.DirectX11.Data.Shaders;
using Infrastructure.Render.DirectX11.Data.Textures;
using Math.Color;

namespace Infrastructure.Render.DirectX11.Data.Materials
{
    public class D3D11Material : IMaterial
    {
        public IShaderProgram ShaderProgram { get; }
        public ITexture AlbedoTexture { get; }
        public ITexture NormalTexture { get; }

        public ColorHDR AlbedoColor { get; }
        public float Metallic { get; }
        public float Roughness { get; }
        public float Emission { get; }

        public D3D11Material(D3D11Texture albedo, D3D11Texture normal, D3D11ShaderProgram shader, MaterialData data)
        {
            AlbedoTexture = albedo;
            NormalTexture = normal;
            ShaderProgram = shader;
            AlbedoColor = data.AlbedoColor;
            Metallic = data.Metallic;
            Roughness = data.Roughness;
            Emission = data.Emission;
        }

        public void Dispose()
        {
            AlbedoTexture?.Dispose();
            NormalTexture?.Dispose();
        }
    }
}