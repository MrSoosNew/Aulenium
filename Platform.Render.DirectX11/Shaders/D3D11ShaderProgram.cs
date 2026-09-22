using Core.Render.Buffers;
using Core.Render.Shaders;
using Core.Render.Textures;
using Core.Render.States.SamplerStates;
using Platform.Render.DirectX11.Buffers;
using Platform.Render.DirectX11.Textures;
using System.Runtime.CompilerServices;
using Vortice.Direct3D11;

namespace Platform.Render.DirectX11.Shaders
{
    public class D3D11ShaderProgram(ID3D11VertexShader vs, ID3D11PixelShader ps, ID3D11InputLayout layout, D3D11Buffer constantBuffer) : IShaderProgram
    {
        private readonly D3D11ConstantBufferWriter bufferWriter = new(constantBuffer);
        private readonly D3D11Texture[] boundTextures = new D3D11Texture[8];
        private readonly SamplerStateDescription?[] boundSamplers = new SamplerStateDescription?[8];

        public ID3D11VertexShader VertexShader => vs;
        public ID3D11PixelShader PixelShader => ps;
        public ID3D11InputLayout InputLayout => layout;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetConstants<T>(T constants) where T : unmanaged
        {
            bufferWriter.Reset();
            bufferWriter.WriteStructure(constants);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetTexture(int slot, ITexture texture)
        {
            if (slot >= boundTextures.Length)
                throw new ArgumentOutOfRangeException(nameof(slot), $"Слот должен быть от 0 до {boundTextures.Length - 1}");

            boundTextures[slot] = (D3D11Texture)texture;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetSampler(int slot, SamplerStateDescription sampler)
        {
            if (slot >= boundSamplers.Length)
                throw new ArgumentOutOfRangeException(nameof(slot), $"Слот семплера должен быть от 0 до {boundSamplers.Length - 1}");

            boundSamplers[slot] = sampler;
        }

        public byte[] GetConstantBufferData()
        {
            return bufferWriter.GetBytes();
        }

        public IBuffer GetConstantBuffer()
        {
            return constantBuffer;
        }

        public ReadOnlySpan<ITexture> GetBoundTextures() => (ReadOnlySpan<ITexture>)boundTextures;

        public ReadOnlySpan<SamplerStateDescription?> GetBoundSamplersDescriptions() => boundSamplers.AsSpan();

        public void ResetState()
        {
            bufferWriter.Reset();
            Array.Clear(boundTextures, 0, boundTextures.Length);
            Array.Clear(boundSamplers, 0, boundSamplers.Length);
        }

        public void Dispose()
        {
            vs?.Dispose();
            ps?.Dispose();
            layout?.Dispose();
            constantBuffer?.Dispose();
            ResetState();
        }
    }
}