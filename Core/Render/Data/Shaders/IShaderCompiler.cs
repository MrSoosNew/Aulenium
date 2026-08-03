using Core.Resources.Data.Shaders;

namespace Core.Render.Data.Shaders
{
    public interface IShaderCompiler
    {
        public byte[] Compile(string hlslSource, ShaderData data, string cachePath = null);
    }
}