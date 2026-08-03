using Core.Render.Data.Shaders;
using Core.Render.Factories;
using Core.Resources.Data.Shaders;
using Infrastructure.Render.DirectX11.Data.Buffers;
using Infrastructure.Render.DirectX11.Data.Shaders;
using Vortice.D3DCompiler;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.Direct3D11.Shader;

namespace Infrastructure.Render.DirectX11.Factories
{
    public class D3D11ShaderFactory : IShaderFactory
    {
        private readonly ID3D11Device device;
        private readonly IBufferFactory bufferFactory;
        private readonly IShaderCompiler shaderCompiler;

        public D3D11ShaderFactory(ID3D11Device device, IBufferFactory bufferFactory, IShaderCompiler shaderCompiler)
        {
            this.device = device;
            this.bufferFactory = bufferFactory;
            this.shaderCompiler = shaderCompiler;
        }

        public IShader CreateShader(Shader shader, string cachePath = null)
        {
            var bytecode = shaderCompiler.Compile(shader.Source, shader.Data, cachePath);

            return new D3D11Shader(shader.Data.Type, shader.Data.EntryPoint, bytecode);
        }

        public IShaderProgram CreateShaderProgram(IShader vertexShader, IShader pixelShader, int initialConstantBufferSize = 256)
        {
            var vs = device.CreateVertexShader(vertexShader.Bytecode);
            var ps = device.CreatePixelShader(pixelShader.Bytecode);

            ID3D11InputLayout layout = null;
            int requiredBufferSize = initialConstantBufferSize;

            using (var vsReflection = Compiler.Reflect<ID3D11ShaderReflection>(vertexShader.Bytecode))
            {
                requiredBufferSize = GetMaxCBufferSize(vsReflection, requiredBufferSize);

                if (HasUserDefinedInputs(vsReflection))
                {
                    layout = device.CreateInputLayout(D3D11VertexLayout.Elements, vertexShader.Bytecode);
                }
            }

            using (var psReflection = Compiler.Reflect<ID3D11ShaderReflection>(pixelShader.Bytecode))
            {
                requiredBufferSize = GetMaxCBufferSize(psReflection, requiredBufferSize);
            }

            int alignedSize = (requiredBufferSize + 15) & ~15;

            var constantBuffer = bufferFactory.CreateConstantBuffer(alignedSize);

            return new D3D11ShaderProgram(vs, ps, layout, (D3D11Buffer)constantBuffer);
        }

        private static int GetMaxCBufferSize(ID3D11ShaderReflection reflection, int currentMax)
        {
            var desc = reflection.Description;
            int max = currentMax;

            for (uint i = 0; i < desc.ConstantBuffers; i++)
            {
                var cbDesc = reflection.GetConstantBufferByIndex(i).Description;
                if (cbDesc.Size > max)
                {
                    max = (int)cbDesc.Size;
                }
            }

            return max;
        }

        private static bool HasUserDefinedInputs(ID3D11ShaderReflection reflection)
        {
            var description = reflection.Description;

            for (int i = 0; i < description.InputParameters; i++)
            {
                var param = reflection.GetInputParameterDescription((uint)i);

                if (param.SystemValueType == SystemValueType.Undefined)
                {
                    return true;
                }
            }

            return false;
        }
    }
}