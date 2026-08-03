using Core.Render.Contract;
using Core.Resources.Data.Render;

namespace Engine_Test.Mocks
{
    public class MockShaderCompiler : IShaderCompiler
    {
        public int CompileCount { get; private set; }
        public string LastSource { get; private set; }
        public ShaderType LastType { get; private set; }
        public string LastEntryPoint { get; private set; }
        public string LastCachePuth { get; private set; }

        public byte[] Compile(string hlslSource, ShaderData data, string cachePath = null)
        {
            CompileCount++;
            LastSource = hlslSource;
            LastType = data.Type;
            LastEntryPoint = data.EntryPoint;
            LastCachePuth = cachePath;

            return new byte[] { 0x01, 0x02, 0x03, 0x04 };
        }
    }
}