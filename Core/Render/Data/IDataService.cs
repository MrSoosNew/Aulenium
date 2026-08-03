using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;

namespace Core.Render.Data
{
    public interface IDataService : IDisposable
    {
        public IMesh GetRenderMesh(string meshKey);
        public ITexture GetTexture(string textureKey);
        public IMaterial GetMaterial(string materialKey);
        public IShader GetShader(string shaderKey);
        public IShaderProgram GetShaderProgram(string programKey, string vertexShaderKey, string pixelShaderKey);
        public IBuffer GetFullscreenTriangleBuffer();
    }
}