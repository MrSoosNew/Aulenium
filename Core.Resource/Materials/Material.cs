using Core.Math.Color;

namespace Core.Resource.Materials
{
    public readonly record struct MaterialData
    {
        public readonly string AlbedoTextureKey;
        public readonly string NormalMapKey;
        public readonly ColorHDR AlbedoColor;
        public readonly float Metallic;
        public readonly float Roughness;
        public readonly float Emission;

        public MaterialData(string albedoTextureKey, string normalMapKey, ColorHDR albedoColor, float metallic, float roughness, float emission)
        {
            AlbedoTextureKey = albedoTextureKey;
            NormalMapKey = normalMapKey;
            AlbedoColor = albedoColor;
            Metallic = metallic;
            Roughness = roughness;
            Emission = emission;
        }
    }

    public class Material(string key, MaterialData data, string fullPath = "") : IResource
    {
        public string Key => key;
        public string FullPath => fullPath;
        public MaterialData Data => data;
    }
}