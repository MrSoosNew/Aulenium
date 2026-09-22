namespace Core.Render.States.RenderStates
{
    public static class DefaultRenderState
    {
        public static readonly DepthStencilStateDescription OpaqueDepth = new(
            depthEnable : true,
            depthWriteMask : RenderDepthWriteMask.All,
            depthFunction : RenderComparisonFunction.Less);

        public static readonly DepthStencilStateDescription DisabledDepth = new(
            depthEnable : false,
            depthWriteMask : RenderDepthWriteMask.Zero,
            depthFunction : RenderComparisonFunction.Always);

        public static readonly DepthStencilStateDescription DepthReadLessEqual = new(
            depthEnable : true,
            depthWriteMask : RenderDepthWriteMask.Zero,
            depthFunction : RenderComparisonFunction.LessEqual);

        public static readonly RasterizerStateDescription CullNone = new(
            cullMode : RenderCullMode.None,
            fillMode : RenderFillMode.Solid,
            frontCounterClockwise : true,
            depthClipEnable : false);

        public static readonly BlendStateDescription AdditiveBlend = new(
            alphaToCoverageEnable : false,
            renderTarget : new TargetBlendDescription(
                blendEnable : true,
                sourceBlend : RenderBlendOption.One,
                destinationBlend : RenderBlendOption.One,
                blendOperation : RenderBlendOperation.Add,
                sourceBlendAlpha : RenderBlendOption.One,
                destinationBlendAlpha : RenderBlendOption.One,
                blendOperationAlpha : RenderBlendOperation.Add,
                targetWriteMask : RenderTargetWriteMask.All));
    }
}