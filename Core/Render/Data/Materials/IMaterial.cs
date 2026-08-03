using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Math.Color;

namespace Core.Render.Data.Materials
{
    public interface IMaterial : IDisposable
    {
        public IShaderProgram ShaderProgram { get; }
        public ITexture AlbedoTexture { get; }
        public ITexture NormalTexture { get; }
        public ColorHDR AlbedoColor { get; }
        public float Metallic { get; }
        public float Roughness { get; }
        public float Emission { get; }
    }
}