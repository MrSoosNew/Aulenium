using Core.Render.Data.Buffers;
using Core.Render.Data.Textures;

namespace Core.Render.Data.Shaders
{
    public interface IShaderProgram : IDisposable
    {
        public void SetConstants<T>(T constants) where T : unmanaged;
        public void SetTexture(string name, ITexture texture);
        public void SetTexture(int slot, ITexture texture);
        public void ResetBufferWriter();
        public byte[] GetConstantBufferData();
        public IBuffer GetConstantBuffer();
        public void ResetState();
    }
}