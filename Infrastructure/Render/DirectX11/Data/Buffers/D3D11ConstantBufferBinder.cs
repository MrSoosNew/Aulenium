using Infrastructure.Render.DirectX11.Data.Shaders;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Buffers
{
    public class D3D11ConstantBufferBinder(
        ID3D11DeviceContext context,
        D3D11BufferFactory bufferFactory)
    {
        public void Bind(D3D11ShaderProgram shader)
        {
            var constantBuffer = shader.GetConstantBuffer();
            if (constantBuffer == null) 
                return;

            var constantData = shader.GetConstantBufferData();
            if (constantData != null && constantData.Length > 0)
                constantBuffer = bufferFactory.Update(constantBuffer, constantData);

            var buffer = (constantBuffer as D3D11Buffer)?.Buffer;
            if (buffer == null) 
                return;

            context.VSSetConstantBuffer(0, buffer);
            context.PSSetConstantBuffer(0, buffer);
        }
    }
}