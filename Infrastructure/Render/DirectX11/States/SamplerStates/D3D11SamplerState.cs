using Core.Render.States.SamplerStates;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.States.SamplerStates
{
    public class D3D11SamplerState : ISamplerState
    {
        public ID3D11SamplerState State { get; }

        public D3D11SamplerState(ID3D11SamplerState state)
        {
            State = state;
        }

        public void Dispose()
        {
            State?.Dispose();
        }
    }
}