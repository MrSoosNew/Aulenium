using Core.Resources.Data.Geometries;
using Vortice.Direct3D;

namespace Infrastructure.Render.DirectX11.Adapters
{
    public static class D3D11PrimitiveTopologyAdapter
    {
        public static PrimitiveTopology ToD3D11PrimitiveTopology(RenderPrimitiveTopology topology)
        {
            return topology switch
            {
                RenderPrimitiveTopology.TriangleList => PrimitiveTopology.TriangleList,
                RenderPrimitiveTopology.TriangleStrip => PrimitiveTopology.TriangleStrip,
                RenderPrimitiveTopology.LineList => PrimitiveTopology.LineList,
                RenderPrimitiveTopology.LineStrip => PrimitiveTopology.LineStrip,
                RenderPrimitiveTopology.PointList => PrimitiveTopology.PointList,
                _ => PrimitiveTopology.TriangleList
            };
        }
    }
}