using Core.Render.Frame;
using Math.Color;

namespace Core.Resources.Data.Materials
{
    public struct MaterialData
    {
        public string VertexShaderKey { get; set; }
        public string PixelShaderKey { get; set; }
        public string AlbedoTextureKey { get; set; }
        public string NormalMapKey { get; set; }

        public ColorHDR AlbedoColor { get; set; }
        public float Metallic { get; set; }
        public float Roughness { get; set; }
        public float Emission { get; set; }
        public RenderQueue RenderQueue { get; set; }
    }

    public class Material : IResource
    {
        public string Key { get; set; }
        public MaterialData Data { get; set; }
    }
}