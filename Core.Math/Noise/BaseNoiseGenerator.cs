namespace Core.Math.Noise
{
    public abstract class BaseNoiseGenerator : INoiseGenerator
    {
        public abstract float Get2DNoise(float x, float y);
        public abstract float Get3DNoise(float x, float y, float z);

        public virtual float Get2DFractalNoise(float x, float y, int octaves, float persistence = 0.5f, float lacunarity = 2.0f)
        {
            float total = 0f, frequency = 1f, amplitude = 1f, maxValue = 0f;

            for (int i = 0; i < octaves; i++)
            {
                total += Get2DNoise(x * frequency, y * frequency) * amplitude;
                maxValue += amplitude;
                amplitude *= persistence;
                frequency *= lacunarity;
            }

            return total / maxValue;
        }

        public virtual float Get3DFractalNoise(float x, float y, float z, int octaves, float persistence = 0.5f, float lacunarity = 2.0f)
        {
            float total = 0f, frequency = 1f, amplitude = 1f, maxValue = 0f;

            for (int i = 0; i < octaves; i++)
            {
                total += Get3DNoise(x * frequency, y * frequency, z * frequency) * amplitude;
                maxValue += amplitude;
                amplitude *= persistence;
                frequency *= lacunarity;
            }

            return total / maxValue;
        }
    }
}