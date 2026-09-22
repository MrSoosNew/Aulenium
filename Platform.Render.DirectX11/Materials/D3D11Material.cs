using Core.Render.Materials;
using Core.Render.Textures;
using Core.Resource.Materials;
using Core.Math.Color;

namespace Platform.Render.DirectX11.Materials
{
    public class D3D11Material(ITexture albedo, ITexture normal, MaterialData data) : IMaterial
    {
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