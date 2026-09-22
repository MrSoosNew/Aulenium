using Core.Resource.Geometries;
using Platform.Render.DirectX11.Buffers;
using Platform.Render.DirectX11.Shaders;
using Platform.Render.DirectX11.States.SamplerStates;
using Platform.Render.DirectX11.Textures;
using Platform.Render.DirectX11.Topology;
using Vortice.Direct3D11;

namespace Platform.Render.DirectX11
{
    public class D3D11DrawService : IDisposable
    {
        private readonly D3D11SamplerStateService samplerStateService;
        private readonly D3D11ShaderBinder shaderBinder;
        private readonly D3D11ConstantBufferBinder constantBufferBinder;
        private readonly D3D11VertexBufferBinder vertexBufferBinder;
        private readonly D3D11IndexBufferBinder indexBufferBinder;
        private readonly D3D11TextureBinder textureBinder;
        private readonly D3D11SamplerStateBinder samplerStateBinder;
        private readonly D3D11TopologyBinder topologyBinder;

        public D3D11DrawService(
            ID3D11DeviceContext context,
            D3D11BufferFactory bufferFactory,
            D3D11SamplerStateFactory samplerStateFactory)
        {
            samplerStateService = new(samplerStateFactory);

            shaderBinder = new(context);
            constantBufferBinder = new(context, bufferFactory);
            vertexBufferBinder = new(context);
            indexBufferBinder = new(context);
            textureBinder = new(context);
            samplerStateBinder = new(context, samplerStateService);
            topologyBinder = new(context);
        }

        public bool PrepareDraw(D3D11Buffer vertexBuffer, D3D11ShaderProgram shader)
        {
            if (shader == null || vertexBuffer == null)
                return false;

            BindShader(shader);
            BindConstantBuffer(shader);
            BindTextures(shader);
            BindSamplers(shader);

            shader.ResetState();

            return true;
        }

        public void BindVertexBuffer(D3D11Buffer vertexBuffer)
        {
            vertexBufferBinder.Bind(vertexBuffer);
        }

        public void BindIndexBuffer(D3D11Buffer indexBuffer)
        {
            indexBufferBinder.Bind(indexBuffer);
        }

        private void BindConstantBuffer(D3D11ShaderProgram shader)
        {
            constantBufferBinder.Bind(shader);
        }

        private void BindShader(D3D11ShaderProgram shader)
        {
            shaderBinder.Bind(shader);
        }

        private void BindTextures(D3D11ShaderProgram shader)
        {
            textureBinder.Bind(shader);
        }

        private void BindSamplers(D3D11ShaderProgram shader)
        {
            samplerStateBinder.Bind(shader);
        }

        public void BindTopology(RenderPrimitiveTopology topology)
        {
            topologyBinder.Bind(topology);
        }

        public void ResetTracking()
        {
            textureBinder.Reset();
            shaderBinder.Reset();
            vertexBufferBinder.Reset();
            indexBufferBinder.Reset();
            topologyBinder.Reset();
        }

        public void Dispose()
        {
            ResetTracking();

            samplerStateService.Dispose();
        }
    }
}