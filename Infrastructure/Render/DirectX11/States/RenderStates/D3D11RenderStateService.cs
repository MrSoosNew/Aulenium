using Core.Render.States.RenderStates;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.States.RenderStates
{
    public class D3D11RenderStateService(ID3D11DeviceContext context, D3D11RenderStateFactory stateFactory) : IDisposable
    {
        private readonly Dictionary<RasterizerStateDescription, D3D11RasterizerState> rasterizerCache = [];
        private readonly Dictionary<DepthStencilStateDescription, D3D11DepthStencilState> depthStencilCache = [];
        private readonly Dictionary<BlendStateDescription, D3D11BlendState> blendCache = [];

        private ID3D11RasterizerState activeRasterizer;
        private ID3D11DepthStencilState activeDepthStencil;
        private ID3D11BlendState activeBlend;

        public void SetRasterizerState(RasterizerStateDescription description)
        {
            if (!rasterizerCache.TryGetValue(description, out var state))
            {
                state = (D3D11RasterizerState)stateFactory.CreateRasterizerState(description);
                rasterizerCache[description] = state;
            }

            var nativeState = state.State;

            if (activeRasterizer == nativeState)
                return;

            activeRasterizer = nativeState;
            context.RSSetState(nativeState);
        }

        public void SetDepthStencilState(DepthStencilStateDescription description)
        {
            if (!depthStencilCache.TryGetValue(description, out var state))
            {
                state = (D3D11DepthStencilState)stateFactory.CreateDepthStencilState(description);
                depthStencilCache[description] = state;
            }

            var nativeState = state.State;

            if (activeDepthStencil == nativeState)
                return;

            activeDepthStencil = nativeState;
            context.OMSetDepthStencilState(nativeState);
        }

        public void SetBlendState(BlendStateDescription description)
        {
            if (!blendCache.TryGetValue(description, out var state))
            {
                state = (D3D11BlendState)stateFactory.CreateBlendState(description);
                blendCache[description] = state;
            }

            var nativeState = state.State;
            if (activeBlend == nativeState)
                return;

            activeBlend = nativeState;
            context.OMSetBlendState(nativeState);
        }

        public void ResetRasterizerState()
        {
            if (activeRasterizer == null)
                return;

            activeRasterizer = null;
            context.RSSetState(null);
        }

        public void ResetDepthStencilState()
        {
            if (activeDepthStencil == null)
                return;

            activeDepthStencil = null;
            context.OMSetDepthStencilState(null);
        }

        public void ResetBlendState()
        {
            if (activeBlend == null)
                return;

            activeBlend = null;
            context.OMSetBlendState(null);
        }

        public void Dispose()
        {
            foreach (var state in rasterizerCache.Values)
                state?.Dispose();
            foreach (var state in depthStencilCache.Values)
                state?.Dispose();
            foreach (var state in blendCache.Values)
                state?.Dispose();

            rasterizerCache.Clear();
            depthStencilCache.Clear();
            blendCache.Clear();

            activeRasterizer = null;
            activeDepthStencil = null;
            activeBlend = null;
        }
    }
}