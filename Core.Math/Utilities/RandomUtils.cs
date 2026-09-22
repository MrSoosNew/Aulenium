namespace Core.Math.Utilities
{
    public struct RandomUtils
    {
        private uint state;

        public RandomUtils(uint seed)
        {
            state = seed == 0 ? 1 : seed;
        }

        public float NextFloat()
        {
            uint x = state;

            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            state = x;

            return (float)x / uint.MaxValue;
        }

        public float NextFloatSigned()
        {
            return NextFloat() * 2.0f - 1.0f;
        }

        public int NextInt(int maxExclusive)
        {
            return (int)(NextFloat() * maxExclusive);
        }

        public int NextInt(int min, int maxExclusive)
        {
            return min + NextInt(maxExclusive - min);
        }

        public static int Hash(int x, int y, int z, uint seed)
        {
            int hash = (int)seed;

            hash ^= x;
            hash *= unchecked((int)0x85ebca6b);
            hash ^= y;
            hash *= unchecked((int)0xc2b2ae35);
            hash ^= z;
            hash *= unchecked((int)0x27d4eb2f);

            return hash;
        }
    }
}