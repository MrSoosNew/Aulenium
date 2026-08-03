using Core.Render.Data.Materials;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Resources.Data.Materials;

namespace Core.Render.Factories
{
    public interface IMaterialFactory
    {
        IMaterial CreateRenderMaterial(MaterialData data, IShaderProgram shaderProgram, ITexture albedo, ITexture normal);
    }
}