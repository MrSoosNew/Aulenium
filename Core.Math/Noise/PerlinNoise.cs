using Core.Math.Utilities;

namespace Core.Math.Noise
{
    public class PerlinNoise : BaseNoiseGenerator
    {
        private readonly uint Seed;

        public PerlinNoise(int seed)
        {
            Seed = (uint)seed == 0 ? 1 : (uint)seed;
        }

        public override float Get2DNoise(float x, float y)
        {
            int cellX = (int)MathUtils.Floor(x);
            int cellY = (int)MathUtils.Floor(y);

            float localX = x - cellX;
            float localY = y - cellY;

            float fadeX = Fade(localX);
            float fadeY = Fade(localY);

            int h00 = RandomUtils.Hash(cellX, cellY, 0, Seed);
            int h10 = RandomUtils.Hash(cellX + 1, cellY, 0, Seed);
            int h01 = RandomUtils.Hash(cellX, cellY + 1, 0, Seed);
            int h11 = RandomUtils.Hash(cellX + 1, cellY + 1, 0, Seed);

            float g00 = Grad(h00, localX, localY, 0f);
            float g10 = Grad(h10, localX - 1f, localY, 0f);
            float g01 = Grad(h01, localX, localY - 1f, 0f);
            float g11 = Grad(h11, localX - 1f, localY - 1f, 0f);

            float xLerp0 = Lerp(fadeX, g00, g10);
            float xLerp1 = Lerp(fadeX, g01, g11);

            return Lerp(fadeY, xLerp0, xLerp1);
        }

        public override float Get3DNoise(float x, float y, float z)
        {
            int cellX = (int)MathUtils.Floor(x);
            int cellY = (int)MathUtils.Floor(y);
            int cellZ = (int)MathUtils.Floor(z);

            float localX = x - cellX;
            float localY = y - cellY;
            float localZ = z - cellZ;

            float fadeX = Fade(localX);
            float fadeY = Fade(localY);
            float fadeZ = Fade(localZ);

            int h000 = RandomUtils.Hash(cellX, cellY, cellZ, Seed);
            int h100 = RandomUtils.Hash(cellX + 1, cellY, cellZ, Seed);
            int h010 = RandomUtils.Hash(cellX, cellY + 1, cellZ, Seed);
            int h110 = RandomUtils.Hash(cellX + 1, cellY + 1, cellZ, Seed);
            int h001 = RandomUtils.Hash(cellX, cellY, cellZ + 1, Seed);
            int h101 = RandomUtils.Hash(cellX + 1, cellY, cellZ + 1, Seed);
            int h011 = RandomUtils.Hash(cellX, cellY + 1, cellZ + 1, Seed);
            int h111 = RandomUtils.Hash(cellX + 1, cellY + 1, cellZ + 1, Seed);

            float g000 = Grad(h000, localX, localY, localZ);
            float g100 = Grad(h100, localX - 1f, localY, localZ);
            float g010 = Grad(h010, localX, localY - 1f, localZ);
            float g110 = Grad(h110, localX - 1f, localY - 1f, localZ);
            float g001 = Grad(h001, localX, localY, localZ - 1f);
            float g101 = Grad(h101, localX - 1f, localY, localZ - 1f);
            float g011 = Grad(h011, localX, localY - 1f, localZ - 1f);
            float g111 = Grad(h111, localX - 1f, localY - 1f, localZ - 1f);

            float xLerp00 = Lerp(fadeX, g000, g100);
            float xLerp10 = Lerp(fadeX, g010, g110);
            float xLerp01 = Lerp(fadeX, g001, g101);
            float xLerp11 = Lerp(fadeX, g011, g111);

            float yLerp0 = Lerp(fadeY, xLerp00, xLerp10);
            float yLerp1 = Lerp(fadeY, xLerp01, xLerp11);

            return Lerp(fadeZ, yLerp0, yLerp1);
        }

        private static float Fade(float t) => t * t * t * (t * (t * 6 - 15) + 10);
        private static float Lerp(float t, float a, float b) => a + t * (b - a);
        private static float Grad(int hash, float x, float y, float z)
        {
            int h = hash & 15;
            float u = h < 8 ? x : y;
            float v = h < 4 ? y : (h == 12 || h == 14) ? x : z;

            return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
        }
    }
}