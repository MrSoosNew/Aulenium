using Core.Render.States;

namespace Core.Render.Factories
{
    public interface IRenderStateFactory
    {
        IRasterizerState CreateRasterizerState(RasterizerStateDescription description);
        IDepthStencilState CreateDepthStencilState(DepthStencilStateDescription description);
        IBlendState CreateBlendState(BlendStateDescription description);
    }
}