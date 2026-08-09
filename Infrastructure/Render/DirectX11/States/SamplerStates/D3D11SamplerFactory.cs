using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.States.SamplerStates
{
    public class D3D11SamplerFactory : ISamplerStateFactory
    {
        private readonly ID3D11Device device;

        public D3D11SamplerFactory(ID3D11Device device) => this.device = device;

        public ISamplerState CreateSamplerState(SamplerStateDescription description)
        {
            var desc = new SamplerDescription
            {
                Filter = MapFilter(description.Filter),
                AddressU = MapAddressMode(description.AddressU),
                AddressV = MapAddressMode(description.AddressV),
                AddressW = MapAddressMode(description.AddressW),
                ComparisonFunc = MapComparisonFunction(description.ComparisonFunction),
                MaxAnisotropy = (uint)description.MaxAnisotropy,
                MipLODBias = description.MipLODBias,
                MinLOD = description.MinLOD,
                MaxLOD = description.MaxLOD
            };

            return new D3D11SamplerState(device.CreateSamplerState(desc));
        }

        private static Filter MapFilter(RenderTextureFilter filter)
        {
            return filter switch
            {
                RenderTextureFilter.Point => Filter.MinMagMipPoint,
                RenderTextureFilter.Linear => Filter.MinMagMipLinear,
                RenderTextureFilter.Anisotropic => Filter.Anisotropic,
                RenderTextureFilter.ComparisonPoint => Filter.ComparisonMinMagMipPoint,
                RenderTextureFilter.ComparisonLinear => Filter.ComparisonMinMagMipLinear,
                RenderTextureFilter.ComparisonAnisotropic => Filter.ComparisonAnisotropic,
                _ => Filter.MinMagMipLinear
            };
        }

        private static TextureAddressMode MapAddressMode(RenderTextureAddressMode mode)
        {
            return mode switch
            {
                RenderTextureAddressMode.Wrap => TextureAddressMode.Wrap,
                RenderTextureAddressMode.Mirror => TextureAddressMode.Mirror,
                RenderTextureAddressMode.Clamp => TextureAddressMode.Clamp,
                RenderTextureAddressMode.Border => TextureAddressMode.Border,
                RenderTextureAddressMode.MirrorOnce => TextureAddressMode.MirrorOnce,
                _ => TextureAddressMode.Wrap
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
                _ => ComparisonFunction.Never
            };
        }
    }
}