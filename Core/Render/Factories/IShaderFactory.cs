using Core.Render.Data.Shaders;
using Core.Resources.Data.Shaders;

namespace Core.Render.Factories
{
    public interface IShaderFactory
    {
        IShader CreateShader(Shader shader, string cachePath = null);
        IShaderProgram CreateShaderProgram(IShader vertexShader, IShader pixelShader, int constantBufferSize);
    }
}