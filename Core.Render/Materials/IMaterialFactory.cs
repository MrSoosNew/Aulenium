using Core.Render.Textures;
using Core.Resource.Materials;

namespace Core.Render.Materials
{
    public interface IMaterialFactory
    {
        IMaterial CreateRenderMaterial(MaterialData data, ITexture albedo, ITexture normal);
    }
}