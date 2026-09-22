using Core.Resource.Shaders;

namespace Core.Render.Shaders
{
    public interface IShaderProgramFactory
    {
        public IShaderProgram CreateShaderProgram(ShaderProgram programResource, string cacheDirectory = null);
    }
}