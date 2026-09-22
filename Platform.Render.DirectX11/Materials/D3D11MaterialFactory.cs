using Core.Render.Materials;
using Core.Render.Textures;
using Core.Resource.Materials;
using Platform.Render.DirectX11.Textures;

namespace Platform.Render.DirectX11.Materials
{
    public class D3D11MaterialFactory : IMaterialFactory
    {
        public IMaterial CreateRenderMaterial(MaterialData data, ITexture albedo, ITexture normal)
        {
            return new D3D11Material((D3D11Texture)albedo, (D3D11Texture)normal, data);
        }
    }
}