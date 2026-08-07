using Core.Resources.Data.Shaders;

namespace Core.Render.Data.Shaders
{
    public interface IShaderProgramFactory
    {
        public IShaderProgram CreateShaderProgram(ShaderProgram programResource, string cacheDirectory = null);
    }
}