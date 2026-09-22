using Core.Math.Vectors;

namespace Core.Math.Bounds
{
    public readonly record struct Bound
    {
        public readonly Vector3 Min;
        public readonly Vector3 Max;

        public Bound(Vector3 min, Vector3 max)
        {
            Min = min;
            Max = max;
        }

        public Vector3 Center => (Min + Max) * 0.5f;
        public Vector3 Size => Max - Min;

        public bool Contains(Vector3 point)
        {
            return point.X >= Min.X && point.X <= Max.X &&
                   point.Y >= Min.Y && point.Y <= Max.Y &&
                   point.Z >= Min.Z && point.Z <= Max.Z;
        }

        public bool Intersects(Bound other)
        {
            return Min.X <= other.Max.X && Max.X >= other.Min.X &&
                   Min.Y <= other.Max.Y && Max.Y >= other.Min.Y &&
                   Min.Z <= other.Max.Z && Max.Z >= other.Min.Z;
        }

        public Bound EncapsulatePoint(Vector3 point)
        {
            return new Bound(Vector3.Min(Min, point), Vector3.Max(Max, point));
        }

        public Bound ExpandWithAmount(float amount)
        {
            Vector3 expansion = new(amount, amount, amount);

            return new Bound(Min - expansion, Max + expansion);
        }

        public static Bound Empty => new(Vector3.One * float.MaxValue, Vector3.One * float.MinValue);
    }
}