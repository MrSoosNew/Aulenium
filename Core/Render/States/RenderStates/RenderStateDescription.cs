namespace Core.Render.States.RenderStates
{
    public enum RenderFillMode
    {
        Solid,
        Wireframe
    }

    public enum RenderCullMode
    {
        None,
        Front,
        Back
    }

    public enum RenderComparisonFunction
    {
        Never,
        Less,
        Equal,
        LessEqual,
        Greater,
        NotEqual,
        GreaterEqual,
        Always
    }

    public enum RenderDepthWriteMask
    {
        Zero,
        All
    }

    public enum DepthStencilOperation
    {
        Zero,
        Replace,
        Keep,
        Invert,
        Increment,
        IncrementSaturate,
        Decrement,
        DecrementSaturate
    }

    public enum RenderBlendOption
    {
        Zero,
        One,
        SourceColor,
        InverseSourceColor,
        SourceAlpha,
        InverseSourceAlpha,
        DestinationColor,
        InverseDestinationColor,
        DestinationAlpha,
        InverseDestinationAlpha
    }

    public enum RenderBlendOperation
    {
        Add,
        Subtract,
        ReverseSubtract,
        Min,
        Max
    }

    public enum RenderTargetWriteMask
    {
        None,
        All,
        Alpha,
        Red,
        Green,
        Blue
    }

    public readonly record struct RasterizerStateDescription
    {
        public readonly RenderFillMode FillMode;
        public readonly RenderCullMode CullMode;
        public readonly bool FrontCounterClockwise;
        public readonly bool DepthClipEnable;

        public RasterizerStateDescription(
            RenderFillMode fillMode = RenderFillMode.Solid,
            RenderCullMode cullMode = RenderCullMode.Back,
            bool frontCounterClockwise = false,
            bool depthClipEnable = true)
        {
            FillMode = fillMode;
            CullMode = cullMode;
            FrontCounterClockwise = frontCounterClockwise;
            DepthClipEnable = depthClipEnable;
        }
    }

    public readonly record struct DepthStencilStateDescription
    {
        public readonly bool DepthEnable;
        public readonly bool StencilEnable;
        public readonly byte StencilReadMask;
        public readonly byte StencilWriteMask;
        public readonly RenderDepthWriteMask DepthWriteMask;
        public readonly RenderComparisonFunction DepthFunction;
        public readonly StencilOperationDescription FrontFaceDescription;
        public readonly StencilOperationDescription BackFaceDescription;

        public DepthStencilStateDescription(
            bool depthEnable = true,
            bool stencilEnable = false,
            byte readMask = 0xFF,
            byte writeMask = 0xFF,
            RenderDepthWriteMask depthWriteMask = RenderDepthWriteMask.All,
            RenderComparisonFunction depthFunction = RenderComparisonFunction.Less,
            StencilOperationDescription frontFase = new StencilOperationDescription(),
            StencilOperationDescription backFase = new StencilOperationDescription())
        {
            DepthEnable = depthEnable;
            StencilEnable = stencilEnable;
            DepthWriteMask = depthWriteMask;
            DepthFunction = depthFunction;
            StencilReadMask = readMask;
            StencilWriteMask = writeMask;
            FrontFaceDescription = frontFase; 
            BackFaceDescription = backFase;
        }
    }

    public readonly record struct TargetBlendDescription
    {
        public readonly bool BlendEnable;
        public readonly RenderBlendOption SourceBlend;
        public readonly RenderBlendOption DestinationBlend;
        public readonly RenderBlendOperation BlendOperation;
        public readonly RenderBlendOption SourceBlendAlpha;
        public readonly RenderBlendOption DestinationBlendAlpha;
        public readonly RenderBlendOperation BlendOperationAlpha;
        public readonly RenderTargetWriteMask TargetWriteMask;
            
        public TargetBlendDescription(
            bool blendEnable = false,
            RenderBlendOption sourceBlend = RenderBlendOption.One,
            RenderBlendOption destinationBlend = RenderBlendOption.Zero,
            RenderBlendOperation blendOperation = RenderBlendOperation.Add,
            RenderBlendOption sourceBlendAlpha = RenderBlendOption.One,
            RenderBlendOption destinationBlendAlpha = RenderBlendOption.Zero,
            RenderBlendOperation blendOperationAlpha = RenderBlendOperation.Add,
            RenderTargetWriteMask targetWriteMask = RenderTargetWriteMask.All)
        {
            BlendEnable = blendEnable;
            SourceBlend = sourceBlend;
            DestinationBlend = destinationBlend;
            BlendOperation = blendOperation;
            SourceBlendAlpha = sourceBlendAlpha;
            DestinationBlendAlpha = destinationBlendAlpha;
            BlendOperationAlpha = blendOperationAlpha;
            TargetWriteMask = targetWriteMask;
        }
    }

    public readonly record struct BlendStateDescription
    {
        public readonly bool AlphaToCoverageEnable;
        public readonly TargetBlendDescription RenderTarget;

        public BlendStateDescription(
            bool alphaToCoverageEnable = false,
            TargetBlendDescription renderTarget = default)
        {
            AlphaToCoverageEnable = alphaToCoverageEnable;
            RenderTarget = renderTarget;
        }
    }

    public readonly record struct StencilOperationDescription
    {
        public readonly DepthStencilOperation FailOperation;
        public readonly DepthStencilOperation DepthFailOperation;
        public readonly DepthStencilOperation PassOperation;
        public readonly RenderComparisonFunction ComparisonFunction;

        public StencilOperationDescription(
            DepthStencilOperation failOperation = DepthStencilOperation.Keep,
            DepthStencilOperation depthFailOperation = DepthStencilOperation.Keep,
            DepthStencilOperation passOperation = DepthStencilOperation.Keep,
            RenderComparisonFunction comparisonFunction = RenderComparisonFunction.Always)
        {
            FailOperation = failOperation;
            DepthFailOperation = depthFailOperation;
            PassOperation = passOperation;
            ComparisonFunction = comparisonFunction;
        }
    }
}