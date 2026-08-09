using Core.Render.Data.Shaders;
using Core.Resources.Data.Shaders;
using Vortice.D3DCompiler;
using Vortice.Direct3D11;
using Vortice.Direct3D11.Shader;

namespace Infrastructure.Render.DirectX11.Data.Shaders.Processors
{
    public class D3D11PixelStageProcessor
    {
        private readonly ID3D11Device device;
        private readonly IShaderCompiler shaderCompiler;

        public D3D11PixelStageProcessor(ID3D11Device device, IShaderCompiler shaderCompiler)
        {
            this.device = device;
            this.shaderCompiler = shaderCompiler;
        }

        public PixelStageResult Process(ShaderProgram programResource, string cacheDirectory, int initialCBufferSize)
        {
            if (!programResource.MetaData.EntryPoints.TryGetValue(ShaderType.Pixel, out var entryPoint))
                return new PixelStageResult(null, initialCBufferSize);

            var shaderName = $"{programResource.MetaData.ShaderKey}_ps";

            var cachePath = !string.IsNullOrEmpty(cacheDirectory)
                ? Path.Combine(cacheDirectory, $"{shaderName}.cso")
                : null;

            var bytecode = shaderCompiler.Compile(programResource.Data.ShaderProgramKey, ShaderType.Pixel, entryPoint, shaderName, cachePath);
            var shader = device.CreatePixelShader(bytecode);

            using var reflection = Compiler.Reflect<ID3D11ShaderReflection>(bytecode);
            int cbufferSize = D3D11ShaderReflectionUtils.GetMaxCBufferSize(reflection, initialCBufferSize);

            return new PixelStageResult(shader, cbufferSize);
        }
    }
}