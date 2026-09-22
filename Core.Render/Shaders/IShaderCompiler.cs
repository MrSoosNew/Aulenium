using Core.Resource.Shaders;

namespace Core.Render.Shaders
{
    public interface IShaderCompiler
    {
        public byte[] Compile(string hlslSource, ShaderType type, string entryPoint, string shaderName = "shader", string cachePath = null);
    }
}