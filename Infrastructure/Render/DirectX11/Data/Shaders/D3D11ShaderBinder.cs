using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Shaders
{
    public class D3D11ShaderBinder(ID3D11DeviceContext context)
    {
        private D3D11ShaderProgram activeShader;

        public void Bind(D3D11ShaderProgram shader)
        {
            if (activeShader == shader) 
                return;

            context.VSSetShader(shader.VertexShader);
            context.PSSetShader(shader.PixelShader);
            context.IASetInputLayout(shader.InputLayout);
            activeShader = shader;
        }

        public void Reset() => activeShader = null;
    }
}