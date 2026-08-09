using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Render.Data.Shaders;

namespace Core.Render.Data
{
    public interface IDataService : IDisposable
    {
        public IMesh GetMesh(string meshKey);
        public IMaterial GetMaterial(string materialKey);
        public IShaderProgram GetShaderProgram(string programKey);
        public IBuffer GetFullscreenTriangleBuffer();
    }
}