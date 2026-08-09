using Core.Render.Data.Buffers;
using Core.Render.Data.Textures;
using Core.Render.States.SamplerStates;

namespace Core.Render.Data.Shaders
{
    public interface IShaderProgram : IDisposable
    {
        public void SetConstants<T>(T constants) where T : unmanaged;
        public void SetTexture(int slot, ITexture texture);
        public void SetSampler(int slot, SamplerStateDescription sampler);
        public byte[] GetConstantBufferData();
        public IBuffer GetConstantBuffer();
        public void ResetState();
    }
}