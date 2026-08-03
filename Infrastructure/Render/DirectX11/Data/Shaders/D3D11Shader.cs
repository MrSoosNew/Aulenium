using Core.Render.Data.Shaders;
using Core.Resources.Data.Shaders;

namespace Infrastructure.Render.DirectX11.Data.Shaders
{
    public class D3D11Shader : IShader
    {
        public ShaderType Type { get; }
        public string EntryPoint { get; }
        public byte[] Bytecode { get; }

        public D3D11Shader(ShaderType type, string entryPoint, byte[] bytecode)
        {
            Type = type;
            EntryPoint = entryPoint;
            Bytecode = bytecode;
        }

        public void Dispose()
        {
            // Bytecode — это массив, освобождать нечего
        }
    }
}