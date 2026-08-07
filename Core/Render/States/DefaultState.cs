namespace Core.Render.States
{
    public static class DefaultState
    {
        public static readonly DepthStencilStateDescription OpaqueDepth = new()
        {
            DepthEnable = true,
            DepthWriteMask = RenderDepthWriteMask.All,
            DepthFunction = RenderComparisonFunction.Less
        };

        public static readonly DepthStencilStateDescription DisabledDepth = new()
        {
            DepthEnable = false,
            DepthWriteMask = RenderDepthWriteMask.Zero,
            DepthFunction = RenderComparisonFunction.Always
        };

        public static readonly DepthStencilStateDescription DepthReadLessEqual = new()
        {
            DepthEnable = true,
            DepthWriteMask = RenderDepthWriteMask.Zero,
            DepthFunction = RenderComparisonFunction.LessEqual
        };

        public static readonly RasterizerStateDescription CullNone = new()
        {
            CullMode = RenderCullMode.None,
            FillMode = RenderFillMode.Solid,
            FrontCounterClockwise = true,
            DepthClipEnable = false
        };

        public static readonly BlendStateDescription AdditiveBlend = new()
        {
            AlphaToCoverageEnable = false,
            RenderTarget = new TargetBlendDescription
            {
                BlendEnable = true,
                SourceBlend = RenderBlendOption.One,
                DestinationBlend = RenderBlendOption.One,
                BlendOperation = RenderBlendOperation.Add,
                SourceBlendAlpha = RenderBlendOption.One,
                DestinationBlendAlpha = RenderBlendOption.One,
                BlendOperationAlpha = RenderBlendOperation.Add,
                TargetWriteMask = RenderTargetWriteMask.All
            }
        };
    }
}