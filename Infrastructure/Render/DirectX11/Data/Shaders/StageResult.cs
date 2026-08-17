using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Shaders
{
    public readonly struct VertexStageResult(ID3D11VertexShader shader, ID3D11InputLayout layout, int cbufferSize)
    {
        public readonly ID3D11VertexShader Shader = shader;
        public readonly ID3D11InputLayout Layout = layout;
        public readonly int CBufferSize = cbufferSize;
    }

    public readonly struct PixelStageResult(ID3D11PixelShader shader, int cbufferSize)
    {
        public readonly ID3D11PixelShader Shader = shader;
        public readonly int CBufferSize = cbufferSize;
    }
}