using Core.Render.Data.Buffers;
using Core.Render.Data.Shaders;
using Core.Resources.Data.Shaders;
using Infrastructure.Render.DirectX11.Data.Buffers;
using Infrastructure.Render.DirectX11.Data.Shaders.Processors;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Shaders
{
    public class D3D11ShaderProgramFactory(ID3D11Device device, D3D11BufferFactory bufferFactory, IShaderCompiler shaderCompiler) : IShaderProgramFactory
    {
        private readonly D3D11VertexStageProcessor vertexProcessor = new(device, shaderCompiler);
        private readonly D3D11PixelStageProcessor pixelProcessor = new(device, shaderCompiler);

        public IShaderProgram CreateShaderProgram(ShaderProgram programResource, string cacheDirectory = null)
        {
            int requiredBufferSize = 256;

            var vsResult = vertexProcessor.Process(programResource, cacheDirectory, requiredBufferSize);
            requiredBufferSize = vsResult.CBufferSize;

            var psResult = pixelProcessor.Process(programResource, cacheDirectory, requiredBufferSize);
            requiredBufferSize = psResult.CBufferSize;

            int alignedSize = (requiredBufferSize + 15) & ~15;
            var constantBuffer = bufferFactory.CreateConstantBuffer(alignedSize);

            return new D3D11ShaderProgram(vsResult.Shader, psResult.Shader, vsResult.Layout, (D3D11Buffer)constantBuffer);
        }
    }
}