using Math.Color;

namespace Core.Resources.Data.Materials
{
    public readonly record struct MaterialData
    {
        public readonly string ShaderProgramKey;
        public readonly string AlbedoTextureKey;
        public readonly string NormalMapKey;
        public readonly ColorHDR AlbedoColor;
        public readonly float Metallic;
        public readonly float Roughness;
        public readonly float Emission;

        public MaterialData(string shaderProgramKey, string albedoTextureKey, string normalMapKey, ColorHDR albedoColor, float metallic, float roughness, float emission)
        {
            ShaderProgramKey = shaderProgramKey;
            AlbedoTextureKey = albedoTextureKey;
            NormalMapKey = normalMapKey;
            AlbedoColor = albedoColor;
            Metallic = metallic;
            Roughness = roughness;
            Emission = emission;
        }
    }

    public class Material(string key, MaterialData data) : IResource
    {
        public string Key { get; set; } = key;
        public MaterialData Data { get; set; } = data;
    }
}