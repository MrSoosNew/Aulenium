using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Shaders;
using Core.Render.States.SamplerStates;
using Core.Resources.Data.Geometries;
using Infrastructure.Render.DirectX11.Adapters;
using Infrastructure.Render.DirectX11.Data.Buffers;
using Infrastructure.Render.DirectX11.Data.Materials;
using Infrastructure.Render.DirectX11.Data.Shaders;
using Infrastructure.Render.DirectX11.Data.Textures;
using Infrastructure.Render.DirectX11.States.SamplerStates;
using Math.Utilities;
using Vortice.Direct3D;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data
{
    public class D3D11DrawBinderService
    {
        private readonly ID3D11DeviceContext context;
        private readonly IBufferFactory bufferFactory;
        private readonly ISamplerStateFactory samplerFactory;

        private readonly ID3D11ShaderResourceView[] textureSlotCache = new ID3D11ShaderResourceView[8];
        private readonly ID3D11SamplerState[] samplerSlotCache = new ID3D11SamplerState[8];

        private D3D11ShaderProgram activeShader;
        private ID3D11Buffer activeVertexBuffer;
        private ID3D11Buffer activeIndexBuffer;
        private PrimitiveTopology? activeTopology;

        public D3D11DrawBinderService(
            ID3D11DeviceContext context,
            IBufferFactory bufferFactory,
            ISamplerStateFactory samplerFactory)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
            this.bufferFactory = bufferFactory ?? throw new ArgumentNullException(nameof(bufferFactory));
            this.samplerFactory = samplerFactory ?? throw new ArgumentNullException(nameof(samplerFactory));
        }

        public bool PrepareDraw(
            IBuffer vertexBuffer,
            IShaderProgram shader,
            IMaterial material,
            out D3D11ShaderProgram dxShader,
            out D3D11Material dxMaterial)
        {
            dxShader = null;
            dxMaterial = null;

            if (shader == null || vertexBuffer == null)
                return false;

            dxShader = (D3D11ShaderProgram)shader;
            dxMaterial = (D3D11Material)material;

            BindShader(dxShader);
            BindConstantBuffer(dxShader);
            BindTextures(dxMaterial, dxShader);
            BindSamplers(dxShader);

            return true;
        }

        public void BindVertexBuffer(IBuffer vertexBuffer)
        {
            if (vertexBuffer is not D3D11Buffer dxBuffer)
                return;

            var rawBuffer = dxBuffer.Buffer;
            if (rawBuffer != null && activeVertexBuffer != rawBuffer)
            {
                activeVertexBuffer = rawBuffer;
                context.IASetVertexBuffer(0, rawBuffer, (uint)D3D11VertexLayout.Stride, 0);
            }
        }

        public void BindIndexBuffer(IBuffer indexBuffer)
        {
            if (indexBuffer is not D3D11Buffer dxBuffer)
                return;

            var rawBuffer = dxBuffer.Buffer;
            if (rawBuffer != null && activeIndexBuffer != rawBuffer)
            {
                activeIndexBuffer = rawBuffer;
                context.IASetIndexBuffer(rawBuffer, Vortice.DXGI.Format.R32_UInt, 0);
            }
        }

        private void BindShader(D3D11ShaderProgram shader)
        {
            if (activeShader != shader)
            {
                context.VSSetShader(shader.VertexShader);
                context.PSSetShader(shader.PixelShader);
                context.IASetInputLayout(shader.InputLayout);
                activeShader = shader;
            }
        }

        private void BindConstantBuffer(D3D11ShaderProgram shader)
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

        private void BindTextures(D3D11Material material, D3D11ShaderProgram shader)
        {
            int maxSlot = 0;

            if (material.AlbedoTexture is D3D11Texture albedo)
            {
                textureSlotCache[0] = albedo.ShaderResourceView;
                maxSlot = (int)MathUtils.Max(maxSlot, 1);
            }

            if (material.NormalTexture is D3D11Texture normal)
            {
                textureSlotCache[1] = normal.ShaderResourceView;
                maxSlot = (int)MathUtils.Max(maxSlot, 2);
            }

            var boundTextures = shader.GetBoundTextures();
            if (!boundTextures.IsEmpty)
            {
                for (int slot = 0; slot < boundTextures.Length; slot++)
                {
                    var texture = boundTextures[slot];
                    if (texture == null)
                        continue;

                    if (texture is D3D11Texture tex)
                        textureSlotCache[slot] = tex.ShaderResourceView;

                    maxSlot = (int)MathUtils.Max(maxSlot, slot + 1);
                }
            }

            if (maxSlot > 0)
            {
                context.PSSetShaderResources(0, (uint)maxSlot, textureSlotCache);
                Array.Clear(textureSlotCache, 0, maxSlot);
            }
        }

        private void BindSamplers(D3D11ShaderProgram shader)
        {
            var boundSamplers = shader.GetBoundSamplers();
            if (boundSamplers.IsEmpty)
                return;

            int maxSlot = 0;

            for (int slot = 0; slot < boundSamplers.Length; slot++)
            {
                var samplerDesc = boundSamplers[slot];
                if (!samplerDesc.HasValue)
                    continue;

                var iSampler = samplerFactory.CreateSamplerState(samplerDesc.Value);

                if (iSampler is D3D11SamplerState dxSampler && dxSampler.State != null)
                {
                    samplerSlotCache[slot] = dxSampler.State;
                    maxSlot = (int)MathUtils.Max(maxSlot, slot + 1);
                }
            }

            if (maxSlot > 0)
            {
                context.PSSetSamplers(0, (uint)maxSlot, samplerSlotCache);
                Array.Clear(samplerSlotCache, 0, maxSlot);
            }
        }

        public void BindTopology(RenderPrimitiveTopology topology)
        {
            var dxTopology = D3D11PrimitiveTopologyAdapter.ToD3D11PrimitiveTopology(topology);

            if (activeTopology != dxTopology)
            {
                context.IASetPrimitiveTopology(dxTopology);
                activeTopology = dxTopology;
            }
        }

        public void ResetTracking()
        {
            activeShader = null;
            activeVertexBuffer = null;
            activeIndexBuffer = null;
            activeTopology = null;
        }
    }
}