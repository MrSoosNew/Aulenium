using Core.Render.States.SamplerStates;
using Platform.Render.DirectX11.States;

namespace Platform.Render.DirectX11
{
    public class D3D11SamplerStateService(D3D11SamplerStateFactory factory) : IDisposable
    {
        private readonly Dictionary<SamplerStateDescription, D3D11SamplerState> cache = [];

        public D3D11SamplerState GetStates(SamplerStateDescription description)
        {
            if (cache.TryGetValue(description, out var sampler))
                return sampler;

            sampler = (D3D11SamplerState)factory.CreateSamplerState(description);
            cache[description] = sampler;

            return sampler;
        }

        public void Dispose()
        {
            foreach (var sampler in cache.Values)
                sampler?.Dispose();

            cache.Clear();
        }
    }
}