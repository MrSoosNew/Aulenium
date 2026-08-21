using Core.Render.Data.Textures;
using Core.Resources.Data.Materials;

namespace Core.Render.Data.Materials
{
    public interface IMaterialFactory
    {
        IMaterial CreateRenderMaterial(MaterialData data, ITexture albedo, ITexture normal);
    }
}