using Core.Math.Utilities;
using Platform.Render.DirectX11.Shaders;
using Vortice.Direct3D11;

namespace Platform.Render.DirectX11.States.SamplerStates
{
    public class D3D11SamplerStateBinder(
        ID3D11DeviceContext context,
        D3D11SamplerStateService samplerStateService)
    {
        private readonly ID3D11SamplerState[] samplerStatesSlot = new ID3D11SamplerState[8];

        public void Bind(D3D11ShaderProgram shader)
        {
            var descriptions = shader.GetBoundSamplersDescriptions();
            if (descriptions.IsEmpty) 
                return;

            int maxSlot = 0;
            for (int slot = 0; slot < descriptions.Length; slot++)
            {
                if (!descriptions[slot].HasValue) 
                    continue;

                samplerStatesSlot[slot] = samplerStateService.GetStates(descriptions[slot].Value).State;
                maxSlot = MathUtils.Max(maxSlot, slot + 1);
            }

            if (maxSlot > 0)
            {
                context.PSSetSamplers(0, (uint)maxSlot, samplerStatesSlot);
                Array.Clear(samplerStatesSlot, 0, maxSlot);
            }
        }
    }
}