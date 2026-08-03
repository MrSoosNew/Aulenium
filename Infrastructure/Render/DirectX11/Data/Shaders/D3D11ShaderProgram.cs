using Core.Render.Data.Buffers;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Infrastructure.Render.DirectX11.Data.Buffers;
using System.Runtime.CompilerServices;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Shaders
{
    public class D3D11ShaderProgram : IShaderProgram
    {
        public ID3D11VertexShader VertexShader { get; }
        public ID3D11PixelShader PixelShader { get; }
        public ID3D11InputLayout InputLayout { get; }

        private readonly D3D11Buffer constantBuffer;
        private readonly D3D11ConstantBufferWriter bufferWriter;

        private readonly ITexture[] boundTextures = new ITexture[8];
        private static readonly Dictionary<string, int> textureSlots = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Albedo"] = 0,
            ["Normal"] = 1,
            ["Metallic"] = 2,
            ["Roughness"] = 3,
            ["Emissive"] = 4,
            ["ShadowMap"] = 5,

            ["GBufferAlbedo"] = 0, 
            ["GBufferNormal"] = 1,
            ["GBufferPBR"] = 2,
            ["DepthBuffer"] = 3
        };

        public D3D11ShaderProgram(ID3D11VertexShader vs, ID3D11PixelShader ps, ID3D11InputLayout layout, D3D11Buffer constantBuffer)
        {
            VertexShader = vs;
            PixelShader = ps;
            InputLayout = layout;
            this.constantBuffer = constantBuffer;
            bufferWriter = new D3D11ConstantBufferWriter((int)constantBuffer.Buffer.Description.ByteWidth);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetConstants<T>(T constants) where T : unmanaged
        {
            bufferWriter.WriteStructure(constants);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetTexture(int slot, ITexture texture)
        {
            if ((uint)slot >= (uint)boundTextures.Length)
                throw new ArgumentOutOfRangeException(nameof(slot), $"Слот должен быть от 0 до {boundTextures.Length - 1}");

            boundTextures[slot] = texture;
        }

        public void SetTexture(string name, ITexture texture)
        {
            if (!textureSlots.TryGetValue(name, out int slot))
                throw new ArgumentException($"Неизвестный тип текстуры: {name}");

            SetTexture(slot, texture);
        }

        public void ResetBufferWriter()
        {
            bufferWriter.Reset();
        }

        public byte[] GetConstantBufferData()
        {
            return bufferWriter.GetBytes();
        }

        public IBuffer GetConstantBuffer()
        {
            return (D3D11Buffer)constantBuffer;
        }

        public ReadOnlySpan<ITexture> GetBoundTextures() => boundTextures;

        public void ResetState()
        {
            bufferWriter.Reset();
            Array.Clear(boundTextures, 0, boundTextures.Length);
        }

        public void Dispose()
        {
            VertexShader?.Dispose();
            PixelShader?.Dispose();
            InputLayout?.Dispose();
            constantBuffer?.Dispose();
            Array.Clear(boundTextures, 0, boundTextures.Length);
        }
    }
}