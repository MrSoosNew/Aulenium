namespace Core.Render.States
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

    public struct RasterizerStateDescription : IEquatable<RasterizerStateDescription>
    {
        public RenderFillMode FillMode { get; set; }
        public RenderCullMode CullMode { get; set; }
        public bool FrontCounterClockwise { get; set; }
        public bool DepthClipEnable { get; set; }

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

        public readonly bool Equals(RasterizerStateDescription other) =>
            FillMode == other.FillMode &&
            CullMode == other.CullMode &&
            FrontCounterClockwise == other.FrontCounterClockwise &&
            DepthClipEnable == other.DepthClipEnable;

        public override readonly bool Equals(object obj) => obj is RasterizerStateDescription other && Equals(other);
        public override readonly int GetHashCode() => HashCode.Combine(FillMode, CullMode, FrontCounterClockwise, DepthClipEnable);

        public static bool operator ==(RasterizerStateDescription left, RasterizerStateDescription right) => left.Equals(right);
        public static bool operator !=(RasterizerStateDescription left, RasterizerStateDescription right) => !left.Equals(right);
    }

    public struct DepthStencilStateDescription : IEquatable<DepthStencilStateDescription>
    {
        public bool DepthEnable { get; set; }
        public bool StencilEnable { get; set; } 
        public byte StencilReadMask {  get; set; }
        public byte StencilWriteMask { get; set; }
        public RenderDepthWriteMask DepthWriteMask { get; set; }
        public RenderComparisonFunction DepthFunction { get; set; }
        public StencilOperationDescription FrontFaceDescription { get; set; }
        public StencilOperationDescription BackFaceDescription { get; set; }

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

        public readonly bool Equals(DepthStencilStateDescription other) =>
            DepthEnable == other.DepthEnable &&
            StencilEnable == other.StencilEnable &&
            StencilReadMask == other.StencilReadMask &&
            StencilWriteMask == other.StencilWriteMask &&
            DepthWriteMask == other.DepthWriteMask &&
            DepthFunction == other.DepthFunction &&
            FrontFaceDescription.Equals(other.FrontFaceDescription) &&
            BackFaceDescription.Equals(other.BackFaceDescription);

        public override readonly bool Equals(object obj) => obj is DepthStencilStateDescription other && Equals(other);
        public override readonly int GetHashCode() => HashCode.Combine(DepthEnable, StencilEnable, StencilReadMask, StencilWriteMask, DepthWriteMask, DepthFunction, FrontFaceDescription, BackFaceDescription);

        public static bool operator ==(DepthStencilStateDescription left, DepthStencilStateDescription right) => left.Equals(right);
        public static bool operator !=(DepthStencilStateDescription left, DepthStencilStateDescription right) => !left.Equals(right);
    }

    public struct TargetBlendDescription : IEquatable<TargetBlendDescription>
    {
        public bool BlendEnable { get; set; }
        public RenderBlendOption SourceBlend { get; set; }
        public RenderBlendOption DestinationBlend { get; set; }
        public RenderBlendOperation BlendOperation { get; set; }
        public RenderBlendOption SourceBlendAlpha { get; set; }
        public RenderBlendOption DestinationBlendAlpha { get; set; }
        public RenderBlendOperation BlendOperationAlpha { get; set; }
        public RenderTargetWriteMask TargetWriteMask { get; set; }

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

        public readonly bool Equals(TargetBlendDescription other) =>
            BlendEnable == other.BlendEnable &&
            SourceBlend == other.SourceBlend &&
            DestinationBlend == other.DestinationBlend &&
            BlendOperation == other.BlendOperation &&
            SourceBlendAlpha == other.SourceBlendAlpha &&
            DestinationBlendAlpha == other.DestinationBlendAlpha &&
            BlendOperationAlpha == other.BlendOperationAlpha &&
            TargetWriteMask == other.TargetWriteMask;

        public override readonly bool Equals(object obj) => obj is TargetBlendDescription other && Equals(other);
        public override readonly int GetHashCode() => HashCode.Combine(BlendEnable, SourceBlend, DestinationBlend, BlendOperation, SourceBlendAlpha, DestinationBlendAlpha, BlendOperationAlpha, TargetWriteMask);

        public static bool operator ==(TargetBlendDescription left, TargetBlendDescription right) => left.Equals(right);
        public static bool operator !=(TargetBlendDescription left, TargetBlendDescription right) => !left.Equals(right);
    }

    public struct BlendStateDescription : IEquatable<BlendStateDescription>
    {
        public bool AlphaToCoverageEnable { get; set; }
        public TargetBlendDescription RenderTarget { get; set; }

        public BlendStateDescription(
            bool alphaToCoverageEnable = false,
            TargetBlendDescription renderTarget = default)
        {
            AlphaToCoverageEnable = alphaToCoverageEnable;
            RenderTarget = renderTarget;
        }

        public readonly bool Equals(BlendStateDescription other) =>
            AlphaToCoverageEnable == other.AlphaToCoverageEnable &&
            RenderTarget.Equals(other.RenderTarget);

        public override readonly bool Equals(object obj) => obj is BlendStateDescription other && Equals(other);
        public override readonly int GetHashCode() => HashCode.Combine(AlphaToCoverageEnable, RenderTarget);

        public static bool operator ==(BlendStateDescription left, BlendStateDescription right) => left.Equals(right);
        public static bool operator !=(BlendStateDescription left, BlendStateDescription right) => !left.Equals(right);
    }

    public struct StencilOperationDescription : IEquatable<StencilOperationDescription>
    {
        public DepthStencilOperation FailOperation { get; set; }
        public DepthStencilOperation DepthFailOperation { get; set; }
        public DepthStencilOperation PassOperation { get; set; }
        public RenderComparisonFunction ComparisonFunction { get; set; }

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

        public readonly bool Equals(StencilOperationDescription other) =>
            FailOperation == other.FailOperation &&
            DepthFailOperation == other.DepthFailOperation &&
            PassOperation == other.PassOperation &&
            ComparisonFunction == other.ComparisonFunction;

        public override readonly bool Equals(object obj) => obj is StencilOperationDescription other && Equals(other);
        public override readonly int GetHashCode() => HashCode.Combine(FailOperation, DepthFailOperation, PassOperation, ComparisonFunction);

        public static bool operator ==(StencilOperationDescription left, StencilOperationDescription right) => left.Equals(right);
        public static bool operator !=(StencilOperationDescription left, StencilOperationDescription right) => !left.Equals(right);
    }
}