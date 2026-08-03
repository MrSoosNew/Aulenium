using Core.Render.Data.Materials;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Render.Factories;
using Core.Resources.Data.Materials;
using Infrastructure.Render.DirectX11.Data.Materials;
using Infrastructure.Render.DirectX11.Data.Shaders;
using Infrastructure.Render.DirectX11.Data.Textures;

namespace Infrastructure.Render.DirectX11.Factories
{
    public class D3D11MaterialFactory : IMaterialFactory
    {
        public IMaterial CreateRenderMaterial(MaterialData data, IShaderProgram shaderProgram, ITexture albedo, ITexture normal)
        {
            return new D3D11Material((D3D11Texture)albedo, (D3D11Texture)normal, (D3D11ShaderProgram)shaderProgram, data);
        }
    }
}