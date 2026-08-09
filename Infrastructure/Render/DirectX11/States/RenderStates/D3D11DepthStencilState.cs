using Core.Render.States.RenderStates;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.States.RenderStates
{
    public class D3D11DepthStencilState : IDepthStencilState
    {
        public ID3D11DepthStencilState State { get; }

        public D3D11DepthStencilState(ID3D11DepthStencilState state)
        {
            State = state;
        }

        public void Dispose()
        {
            State?.Dispose();
        }
    }
}