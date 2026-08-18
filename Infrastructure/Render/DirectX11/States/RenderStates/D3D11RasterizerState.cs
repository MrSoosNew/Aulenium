using Core.Render.States.RenderStates;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.States.RenderStates
{
    public class D3D11RasterizerState(ID3D11RasterizerState state) : IRasterizerState
    {
        public ID3D11RasterizerState State { get; } = state;

        public void Dispose()
        {
            State?.Dispose();
        }
    }
}