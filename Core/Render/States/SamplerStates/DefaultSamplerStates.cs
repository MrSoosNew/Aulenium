using Core.Render.States.RenderStates;

namespace Core.Render.States.SamplerStates
{
    public static class DefaultSamplerStates
    {
        public static readonly SamplerStateDescription LinearWrap = new(
            filter: RenderTextureFilter.Linear,
            addressU: RenderTextureAddressMode.Wrap,
            addressV: RenderTextureAddressMode.Wrap,
            addressW: RenderTextureAddressMode.Wrap
        );

        public static readonly SamplerStateDescription LinearClamp = new(
            filter: RenderTextureFilter.Linear,
            addressU: RenderTextureAddressMode.Clamp,
            addressV: RenderTextureAddressMode.Clamp,
            addressW: RenderTextureAddressMode.Clamp
        );

        public static readonly SamplerStateDescription PointWrap = new(
            filter: RenderTextureFilter.Point,
            addressU: RenderTextureAddressMode.Wrap,
            addressV: RenderTextureAddressMode.Wrap,
            addressW: RenderTextureAddressMode.Wrap
        );

        public static readonly SamplerStateDescription PointClamp = new(
            filter: RenderTextureFilter.Point,
            addressU: RenderTextureAddressMode.Clamp,
            addressV: RenderTextureAddressMode.Clamp,
            addressW: RenderTextureAddressMode.Clamp
        );

        public static readonly SamplerStateDescription AnisotropicWrap = new(
            filter: RenderTextureFilter.Anisotropic,
            addressU: RenderTextureAddressMode.Wrap,
            addressV: RenderTextureAddressMode.Wrap,
            addressW: RenderTextureAddressMode.Wrap,
            maxAnisotropy: 16
        );

        public static readonly SamplerStateDescription AnisotropicClamp = new(
            filter: RenderTextureFilter.Anisotropic,
            addressU: RenderTextureAddressMode.Clamp,
            addressV: RenderTextureAddressMode.Clamp,
            addressW: RenderTextureAddressMode.Clamp,
            maxAnisotropy: 16
        );

        public static readonly SamplerStateDescription ShadowPCF2x2 = new(
            filter: RenderTextureFilter.ComparisonLinear,
            addressU: RenderTextureAddressMode.Border,
            addressV: RenderTextureAddressMode.Border,
            addressW: RenderTextureAddressMode.Border,
            comparisonFunction: RenderComparisonFunction.LessEqual
        );
    }
}