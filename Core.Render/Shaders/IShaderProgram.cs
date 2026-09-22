using Core.Render.Buffers;
using Core.Render.States.SamplerStates;
using Core.Render.Textures;

namespace Core.Render.Shaders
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