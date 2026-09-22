namespace Core.Render.States.RenderStates
{
    public interface IRenderStateFactory
    {
        IRasterizerState CreateRasterizerState(RasterizerStateDescription description);
        IDepthStencilState CreateDepthStencilState(DepthStencilStateDescription description);
        IBlendState CreateBlendState(BlendStateDescription description);
    }
}