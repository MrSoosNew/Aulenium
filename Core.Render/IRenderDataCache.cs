using Core.Render.Buffers;
using Core.Render.Materials;
using Core.Render.Meshes;
using Core.Render.Shaders;

namespace Core.Render
{
    public interface IRenderDataCache : IDisposable
    {
        public IMesh GetMesh(string meshKey);
        public bool TryGetMesh(string meshKey, out IMesh mesh);
        public string GetValidMeshKey(string requestedKey, string defaultKey);

        public IMaterial GetMaterial(string materialKey);
        public bool TryGetMaterial(string materialKey, out IMaterial material);
        public string GetValidMaterialKey(string requestedKey, string defaultKey);

        public IShaderProgram GetShaderProgram(string programKey);
        public bool TryGetShaderProgram(string programKey, out IShaderProgram shaderProgram);
        public string GetValidShaderKey(string requestedKey, string defaultKey);

        public IBuffer GetFullscreenTriangleBuffer();
    }
}