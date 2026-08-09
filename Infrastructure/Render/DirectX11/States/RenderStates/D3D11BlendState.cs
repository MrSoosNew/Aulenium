using Core.Render.States.RenderStates;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.States.RenderStates
{
    public class D3D11BlendState : IBlendState
    {
        public ID3D11BlendState State { get; }

        public D3D11BlendState(ID3D11BlendState state)
        {
            State = state;
        }

        public void Dispose()
        {
            State?.Dispose();
        }
    }
}