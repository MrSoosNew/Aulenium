using Core.Render.States.RenderStates;

namespace Core.Render.States.SamplerStates
{
    public enum RenderTextureFilter
    {
        Point,                  // Точечная фильтрация
        Linear,                 // Билинейная / Трилинейная фильтрация
        Anisotropic,            // Анизотропная фильтрация
        ComparisonPoint,        // Точечная со сравнением
        ComparisonLinear,       // Линейная со сравнением / PCF
        ComparisonAnisotropic   // Анизотропная со сравнением
    }

    public enum RenderTextureAddressMode
    {
        Wrap,       // Повторение
        Mirror,     // Зеркальное повторение
        Clamp,      // Зажатие крайних пикселей
        Border,     // Заполнение цветом границы
        MirrorOnce  // Однократное зеркалирование
    }

    public readonly record struct SamplerStateDescription
    {
        public readonly RenderTextureFilter Filter;
        public readonly RenderTextureAddressMode AddressU;
        public readonly RenderTextureAddressMode AddressV;
        public readonly RenderTextureAddressMode AddressW;
        public readonly RenderComparisonFunction ComparisonFunction;
        public readonly int MaxAnisotropy;
        public readonly float MipLODBias;
        public readonly float MinLOD;
        public readonly float MaxLOD;

        public SamplerStateDescription(
            RenderTextureFilter filter = RenderTextureFilter.Linear,
            RenderTextureAddressMode addressU = RenderTextureAddressMode.Wrap,
            RenderTextureAddressMode addressV = RenderTextureAddressMode.Wrap,
            RenderTextureAddressMode addressW = RenderTextureAddressMode.Wrap,
            RenderComparisonFunction comparisonFunction = RenderComparisonFunction.Never,
            int maxAnisotropy = 16,
            float mipLODBias = 0.0f,
            float minLOD = 0.0f,
            float maxLOD = float.MaxValue)
        {
            Filter = filter;
            AddressU = addressU;
            AddressV = addressV;
            AddressW = addressW;
            ComparisonFunction = comparisonFunction;
            MaxAnisotropy = maxAnisotropy;
            MipLODBias = mipLODBias;
            MinLOD = minLOD;
            MaxLOD = maxLOD;
        }
    }
}