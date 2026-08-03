using Core.Render.Factories;
using Core.Render.States;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.States
{
    public class D3D11StateService : IDisposable
    {
        private readonly ID3D11DeviceContext context;
        private readonly IRenderStateFactory stateFactory;

        private readonly Dictionary<RasterizerStateDescription, IRasterizerState> rasterizerCache = new();
        private readonly Dictionary<DepthStencilStateDescription, IDepthStencilState> depthStencilCache = new();
        private readonly Dictionary<BlendStateDescription, IBlendState> blendCache = new();

        private ID3D11RasterizerState activeRasterizer;
        private ID3D11DepthStencilState activeDepthStencil;
        private ID3D11BlendState activeBlend;

        public D3D11StateService(ID3D11DeviceContext context, IRenderStateFactory stateFactory)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
            this.stateFactory = stateFactory ?? throw new ArgumentNullException(nameof(stateFactory));
        }

        public void SetRasterizerState(RasterizerStateDescription description)
        {
            if (!rasterizerCache.TryGetValue(description, out var state))
            {
                state = stateFactory.CreateRasterizerState(description);
                rasterizerCache[description] = state;
            }

            var nativeState = ((D3D11RasterizerState)state).State;

            if (activeRasterizer == nativeState)
                return;

            activeRasterizer = nativeState;
            context.RSSetState(nativeState);
        }

        public void SetDepthStencilState(DepthStencilStateDescription description)
        {
            if (!depthStencilCache.TryGetValue(description, out var state))
            {
                state = stateFactory.CreateDepthStencilState(description);
                depthStencilCache[description] = state;
            }

            var nativeState = ((D3D11DepthStencilState)state).State;
            if (activeDepthStencil == nativeState)
                return;

            activeDepthStencil = nativeState;
            context.OMSetDepthStencilState(nativeState);
        }

        public void SetBlendState(BlendStateDescription description)
        {
            if (!blendCache.TryGetValue(description, out var state))
            {
                state = stateFactory.CreateBlendState(description);
                blendCache[description] = state;
            }

            var nativeState = ((D3D11BlendState)state).State;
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