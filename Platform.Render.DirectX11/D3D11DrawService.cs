using Core.Render;
using Core.Render.Buffers;
using Core.Render.Shaders;
using Core.Resource.Geometries;
using Platform.Render.DirectX11.Buffers;
using Platform.Render.DirectX11.Shaders;
using Platform.Render.DirectX11.States;
using Vortice.Direct3D11;

namespace Platform.Render.DirectX11;

public class D3D11DrawService : IDrawService, IDisposable
{
    private readonly ID3D11DeviceContext context;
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
        this.context = context;
        samplerStateService = new(samplerStateFactory);

        shaderBinder = new(context);
        constantBufferBinder = new(context, bufferFactory);
        vertexBufferBinder = new(context);
        indexBufferBinder = new(context);
        textureBinder = new(context);
        samplerStateBinder = new(context, samplerStateService);
        topologyBinder = new(context);
    }

    public void Draw(IBuffer vertexBuffer, IShaderProgram shader)
    {
        if (!PrepareDraw((D3D11Buffer)vertexBuffer, (D3D11ShaderProgram)shader))
            return;

        vertexBufferBinder.Bind((D3D11Buffer)vertexBuffer);
        context.Draw((uint)vertexBuffer.Count, 0);
    }

    public void DrawIndexed(IBuffer vertexBuffer, IBuffer indexBuffer, IShaderProgram shader, RenderPrimitiveTopology topology)
    {
        if (!PrepareDraw((D3D11Buffer)vertexBuffer, (D3D11ShaderProgram)shader))
            return;

        vertexBufferBinder.Bind((D3D11Buffer)vertexBuffer);
        indexBufferBinder.Bind((D3D11Buffer)indexBuffer);
        topologyBinder.Bind(topology);
        context.DrawIndexed((uint)indexBuffer.Count, 0, 0);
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

    private bool PrepareDraw(D3D11Buffer vertexBuffer, D3D11ShaderProgram shader)
    {
        if (shader == null || vertexBuffer == null)
            return false;

        shaderBinder.Bind(shader);
        constantBufferBinder.Bind(shader);
        textureBinder.Bind(shader);
        samplerStateBinder.Bind(shader);

        shader.ResetState();

        return true;
    }
}