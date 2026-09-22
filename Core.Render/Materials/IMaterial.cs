using Core.Render.Textures;
using Core.Math.Color;

namespace Core.Render.Materials
{
    public interface IMaterial : IDisposable
    {
        public ITexture AlbedoTexture { get; }
        public ITexture NormalTexture { get; }
        public ColorHDR AlbedoColor { get; }
        public float Metallic { get; }
        public float Roughness { get; }
        public float Emission { get; }
    }
}