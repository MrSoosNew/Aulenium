using Core.Resources.Data.Shaders;

namespace Core.Render.Data.Shaders
{
    public interface IShaderCompiler
    {
        public byte[] Compile(string hlslSource, ShaderType type, string entryPoint, string shaderName = "shader", string cachePath = null);
    }
}