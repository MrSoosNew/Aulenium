using Core.Resources.Data.Geometries;
using Infrastructure.Render.DirectX11.Adapters;
using Vortice.Direct3D;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Topology
{
    public class D3D11TopologyBinder(ID3D11DeviceContext context)
    {
        private PrimitiveTopology? activeTopology;

        public void Bind(RenderPrimitiveTopology topology)
        {
            var dxTopology = D3D11PrimitiveTopologyAdapter.ToD3D11PrimitiveTopology(topology);
            if (activeTopology == dxTopology) 
                return;

            context.IASetPrimitiveTopology(dxTopology);
            activeTopology = dxTopology;
        }

        public void Reset() => activeTopology = null;
    }
}