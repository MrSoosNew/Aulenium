using Infrastructure.Render.DirectX11.Data.Materials;
using Infrastructure.Render.DirectX11.Data.Shaders;
using Math.Utilities;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Textures
{
    public class D3D11TextureBinder(ID3D11DeviceContext context)
    {
        private readonly ID3D11ShaderResourceView[] textureSlotCache = new ID3D11ShaderResourceView[8];

        public void Bind(D3D11Material material, D3D11ShaderProgram shader)
        {
            int maxSlot = 0;

            var albedo = material.AlbedoTexture as D3D11Texture;
            var normal = material.NormalTexture as D3D11Texture;

            textureSlotCache[0] = albedo?.ShaderResourceView;
            textureSlotCache[1] = normal?.ShaderResourceView;

            maxSlot = (int)MathUtils.Max(maxSlot, 2);

            var boundTextures = shader.GetBoundTextures();
            if (!boundTextures.IsEmpty)
            {
                for (int slot = 0; slot < boundTextures.Length; slot++)
                {
                    if (boundTextures[slot] == null)
                        continue;

                    textureSlotCache[slot] = (boundTextures[slot] as D3D11Texture).ShaderResourceView;
                    maxSlot = (int)MathUtils.Max(maxSlot, slot + 1);
                }
            }

            if (maxSlot > 0)
            {
                context.PSSetShaderResources(0, (uint)maxSlot, textureSlotCache);
                Array.Clear(textureSlotCache, 0, maxSlot);
            }
        }

        public void Reset()
        {
            Array.Clear(textureSlotCache, 0, textureSlotCache.Length);
        }
    }
}