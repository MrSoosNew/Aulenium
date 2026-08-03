using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Shaders;
using Core.Render.Factories;
using Infrastructure.Render.DirectX11.Data.Buffers;
using Infrastructure.Render.DirectX11.Data.Materials;
using Infrastructure.Render.DirectX11.Data.Shaders;
using Infrastructure.Render.DirectX11.Data.Textures;
using Math.Utilities;
using Vortice.Direct3D;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Pipelines
{
    public class D3D11DrawBinderService
    {
        private readonly ID3D11DeviceContext context;
        private readonly IBufferFactory bufferFactory;

        private readonly ID3D11ShaderResourceView[] textureSlotCache = new ID3D11ShaderResourceView[8];

        private D3D11ShaderProgram activeShader;
        private ID3D11Buffer activeVertexBuffer;
        private ID3D11Buffer activeIndexBuffer;
        private PrimitiveTopology? activeTopology;

        public D3D11DrawBinderService(ID3D11DeviceContext context, IBufferFactory bufferFactory)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
            this.bufferFactory = bufferFactory ?? throw new ArgumentNullException(nameof(bufferFactory));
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

            if (activeTopology != PrimitiveTopology.TriangleList)
            {
                context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
                activeTopology = PrimitiveTopology.TriangleList;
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
            if (boundTextures != null)
            {
                for (int slot = 0; slot < boundTextures.Length; slot++)
                {
                    var texture = boundTextures[slot];
                    if (texture == null)
                        continue;

                    switch (texture)
                    {
                        case D3D11Texture tex:
                            textureSlotCache[slot] = tex.ShaderResourceView;
                            break;
                        case D3D11Target rt:
                            textureSlotCache[slot] = rt.ShaderResourceView;
                            break;
                    }
                    maxSlot = (int)MathUtils.Max(maxSlot, slot + 1);
                }
            }

            if (maxSlot > 0)
            {
                context.PSSetShaderResources(0, (uint)maxSlot, textureSlotCache);
                Array.Clear(textureSlotCache, 0, maxSlot);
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