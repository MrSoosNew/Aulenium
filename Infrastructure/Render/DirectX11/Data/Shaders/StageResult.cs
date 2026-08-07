using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Shaders
{
    public readonly struct VertexStageResult
    {
        public readonly ID3D11VertexShader Shader;
        public readonly ID3D11InputLayout Layout;
        public readonly int CBufferSize;

        public VertexStageResult(ID3D11VertexShader shader, ID3D11InputLayout layout, int cbufferSize)
        {
            Shader = shader;
            Layout = layout;
            CBufferSize = cbufferSize;
        }
    }

    public readonly struct PixelStageResult
    {
        public readonly ID3D11PixelShader Shader;
        public readonly int CBufferSize;

        public PixelStageResult(ID3D11PixelShader shader, int cbufferSize)
        {
            Shader = shader;
            CBufferSize = cbufferSize;
        }
    }
}