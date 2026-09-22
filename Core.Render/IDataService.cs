using Core.Render.Buffers;
using Core.Render.Materials;
using Core.Render.Meshes;
using Core.Render.Shaders;

namespace Core.Render
{
    public interface IDataService : IDisposable
    {
        public IMesh GetMesh(string meshKey);
        public IMaterial GetMaterial(string materialKey);
        public IShaderProgram GetShaderProgram(string programKey);
        public IBuffer GetFullscreenTriangleBuffer();
    }
}