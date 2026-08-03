using Core.Resources.Data.Shaders;

namespace Core.Render.Data.Shaders
{
    public interface IShader : IDisposable
    {
        public ShaderType Type { get; }
        public string EntryPoint { get; }
        public byte[] Bytecode { get; }
    }
}