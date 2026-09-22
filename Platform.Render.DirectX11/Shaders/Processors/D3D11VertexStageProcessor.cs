using Core.Render.Shaders;
using Core.Resource.Shaders;
using Platform.Render.DirectX11.Buffers;
using Vortice.D3DCompiler;
using Vortice.Direct3D11;
using Vortice.Direct3D11.Shader;

namespace Platform.Render.DirectX11.Shaders.Processors
{
    public class D3D11VertexStageProcessor
    {
        private readonly ID3D11Device device;
        private readonly IShaderCompiler shaderCompiler;

        public D3D11VertexStageProcessor(ID3D11Device device, IShaderCompiler shaderCompiler)
        {
            this.device = device;
            this.shaderCompiler = shaderCompiler;
        }

        public VertexStageResult Process(ShaderProgram programResource, string cacheDirectory, int initialCBufferSize)
        {
            if (!programResource.MetaData.EntryPoints.TryGetValue(ShaderType.Vertex, out var entryPoint))
                return new VertexStageResult(null, null, initialCBufferSize);

            var shaderName = $"{programResource.MetaData.ShaderKey}_vs";

            var cachePath = !string.IsNullOrEmpty(cacheDirectory)
                ? Path.Combine(cacheDirectory, $"{shaderName}.cso")
                : null;

            var bytecode = shaderCompiler.Compile(programResource.Data.ShaderProgramKey, ShaderType.Vertex, entryPoint, shaderName, cachePath);
            var shader = device.CreateVertexShader(bytecode);

            using var reflection = Compiler.Reflect<ID3D11ShaderReflection>(bytecode);
            int cbufferSize = D3D11ShaderReflectionUtils.GetMaxCBufferSize(reflection, initialCBufferSize);

            ID3D11InputLayout layout = null;
            if (D3D11ShaderReflectionUtils.HasUserDefinedInputs(reflection))
                layout = device.CreateInputLayout(D3D11VertexLayout.Elements, bytecode);

            return new VertexStageResult(shader, layout, cbufferSize);
        }
    }
}