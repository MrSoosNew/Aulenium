using System.Globalization;

namespace Core.ECS
{
    public readonly record struct EntityId : IParsable<EntityId>, IFormattable
    {
        public readonly int Value = -1;

        public EntityId(int value)
        {
            Value = value;
        }

        public bool IsNone => Value < 0;

        public static EntityId None => new(-1);

        // IFormattable
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            formatProvider ??= CultureInfo.InvariantCulture;
            return $"{Value.ToString(format, formatProvider)}";
        }

        public override string ToString() => ToString(null, CultureInfo.InvariantCulture);

        // IParseable<Vector2>
        public static EntityId Parse(string s, IFormatProvider? provider)
        {
            if (TryParse(s, provider, out var result))
                return result;
            throw new FormatException($"Cannot parse '{s}' as EntityId");
        }

        public static bool TryParse(string? s, IFormatProvider? provider, out EntityId result)
        {
            result = EntityId.None;

            if (string.IsNullOrWhiteSpace(s))
                return false;

            provider ??= CultureInfo.InvariantCulture;

            try
            {
                var cleaned = s.Trim(' ');

                if (!int.TryParse(cleaned.Trim(), NumberStyles.Integer, provider, out var value))
                    return false;

                result = new EntityId(value);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}