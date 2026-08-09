using Core.Render.States.RenderStates;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.States.RenderStates
{
    public class D3D11StateFactory : IRenderStateFactory
    {
        private readonly ID3D11Device device;

        public D3D11StateFactory(ID3D11Device device) => this.device = device;

        public IRasterizerState CreateRasterizerState(RasterizerStateDescription description)
        {
            var desc = new RasterizerDescription
            {
                FillMode = MapFillMode(description.FillMode),
                CullMode = MapCullMode(description.CullMode),
                FrontCounterClockwise = description.FrontCounterClockwise,
                DepthClipEnable = description.DepthClipEnable
            };

            return new D3D11RasterizerState(device.CreateRasterizerState(desc));
        }

        public IDepthStencilState CreateDepthStencilState(DepthStencilStateDescription description)
        {
            var desc = new DepthStencilDescription
            {
                DepthEnable = description.DepthEnable,
                DepthWriteMask = MapWriteMask(description.DepthWriteMask),
                DepthFunc = MapComparisonFunction(description.DepthFunction),
                StencilEnable = description.StencilEnable,
                StencilReadMask = description.StencilReadMask,
                StencilWriteMask = description.StencilWriteMask,
                FrontFace = MapStencilOperationDescription(description.FrontFaceDescription),
                BackFace = MapStencilOperationDescription(description.BackFaceDescription)
            };

            return new D3D11DepthStencilState(device.CreateDepthStencilState(desc));
        }

        public IBlendState CreateBlendState(BlendStateDescription description)
        {
            var rtDesc = new RenderTargetBlendDescription
            {
                BlendEnable = description.RenderTarget.BlendEnable,
                SourceBlend = MapBlend(description.RenderTarget.SourceBlend),
                DestinationBlend = MapBlend(description.RenderTarget.DestinationBlend),
                BlendOperation = MapBlendOp(description.RenderTarget.BlendOperation),
                SourceBlendAlpha = MapBlend(description.RenderTarget.SourceBlendAlpha),
                DestinationBlendAlpha = MapBlend(description.RenderTarget.DestinationBlendAlpha),
                BlendOperationAlpha = MapBlendOp(description.RenderTarget.BlendOperationAlpha),
                RenderTargetWriteMask = MapBlendMask(description.RenderTarget.TargetWriteMask)
            };

            var desc = new BlendDescription
            {
                AlphaToCoverageEnable = description.AlphaToCoverageEnable,
                RenderTarget = { [0] = rtDesc }
            };

            return new D3D11BlendState(device.CreateBlendState(desc));
        }

        private static FillMode MapFillMode(RenderFillMode mode)
        {
            return mode switch
            {
                RenderFillMode.Solid => FillMode.Solid,
                RenderFillMode.Wireframe => FillMode.Wireframe,
                _ => FillMode.Solid
            };
        }

        private static DepthWriteMask MapWriteMask(RenderDepthWriteMask mask)
        {
            return mask switch
            {
                RenderDepthWriteMask.All => DepthWriteMask.All,
                RenderDepthWriteMask.Zero => DepthWriteMask.Zero,
                _ => DepthWriteMask.Zero
            };
        }

        private static CullMode MapCullMode(RenderCullMode mode)
        {
            return mode switch
            {
                RenderCullMode.None => CullMode.None,
                RenderCullMode.Front => CullMode.Front,
                RenderCullMode.Back => CullMode.Back,
                _ => CullMode.None
            };
        }

        private static ComparisonFunction MapComparisonFunction(RenderComparisonFunction function)
        {
            return function switch
            {
                RenderComparisonFunction.Never => ComparisonFunction.Never,
                RenderComparisonFunction.Less => ComparisonFunction.Less,
                RenderComparisonFunction.Equal => ComparisonFunction.Equal,
                RenderComparisonFunction.LessEqual => ComparisonFunction.LessEqual,
                RenderComparisonFunction.Greater => ComparisonFunction.Greater,
                RenderComparisonFunction.NotEqual => ComparisonFunction.NotEqual,
                RenderComparisonFunction.GreaterEqual => ComparisonFunction.GreaterEqual,
                RenderComparisonFunction.Always => ComparisonFunction.Always,
                _ => ComparisonFunction.Less
            };
        }

        private static DepthStencilOperationDescription MapStencilOperationDescription(StencilOperationDescription description)
        {
            return new DepthStencilOperationDescription
            {
                StencilDepthFailOp = MapDepthStencilOperation(description.DepthFailOperation),
                StencilFailOp = MapDepthStencilOperation(description.FailOperation),
                StencilPassOp = MapDepthStencilOperation(description.PassOperation),
                StencilFunc = MapComparisonFunction(description.ComparisonFunction)
            };
        }

        private static StencilOperation MapDepthStencilOperation(DepthStencilOperation operation)
        {
            return operation switch
            {
                DepthStencilOperation.Zero => StencilOperation.Zero,
                DepthStencilOperation.Replace => StencilOperation.Replace,
                DepthStencilOperation.Keep => StencilOperation.Keep,
                DepthStencilOperation.Invert => StencilOperation.Invert,
                DepthStencilOperation.Increment => StencilOperation.Increment,
                DepthStencilOperation.IncrementSaturate => StencilOperation.IncrementSaturate,
                DepthStencilOperation.Decrement => StencilOperation.Decrement,
                DepthStencilOperation.DecrementSaturate => StencilOperation.DecrementSaturate,
                _ => StencilOperation.Keep
            };
        }

        private static Blend MapBlend(RenderBlendOption option)
        {
            return option switch
            {
                RenderBlendOption.Zero => Blend.Zero,
                RenderBlendOption.One => Blend.One,
                RenderBlendOption.SourceColor => Blend.SourceColor,
                RenderBlendOption.InverseSourceColor => Blend.InverseSourceColor,
                RenderBlendOption.SourceAlpha => Blend.SourceAlpha,
                RenderBlendOption.InverseSourceAlpha => Blend.InverseSourceAlpha,
                RenderBlendOption.DestinationColor => Blend.DestinationColor,
                RenderBlendOption.InverseDestinationColor => Blend.InverseDestinationColor,
                RenderBlendOption.DestinationAlpha => Blend.DestinationAlpha,
                RenderBlendOption.InverseDestinationAlpha => Blend.InverseDestinationAlpha,
                _ => Blend.One
            };
        }

        private static BlendOperation MapBlendOp(RenderBlendOperation operation)
        {
            return operation switch
            {
                RenderBlendOperation.Add => BlendOperation.Add,
                RenderBlendOperation.Subtract => BlendOperation.Subtract,
                RenderBlendOperation.ReverseSubtract => BlendOperation.ReverseSubtract,
                RenderBlendOperation.Min => BlendOperation.Min,
                RenderBlendOperation.Max => BlendOperation.Max,
                _ => BlendOperation.Add
            };
        }

        private static ColorWriteEnable MapBlendMask(RenderTargetWriteMask mask)
        {
            return mask switch
            {
                RenderTargetWriteMask.None => ColorWriteEnable.None,
                RenderTargetWriteMask.All => ColorWriteEnable.All,
                RenderTargetWriteMask.Alpha => ColorWriteEnable.Alpha,
                RenderTargetWriteMask.Red => ColorWriteEnable.Red,
                RenderTargetWriteMask.Green => ColorWriteEnable.Green,
                RenderTargetWriteMask.Blue => ColorWriteEnable.Blue,
                _ => ColorWriteEnable.All
            };
        }
    }
}