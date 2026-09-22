namespace Core.Math.Noise
{
    public interface INoiseGenerator
    {
        float Get2DNoise(float x, float y);

        float Get2DFractalNoise(float x, float y, int octaves, float persistence = 0.5f, float lacunarity = 2.0f);

        float Get3DNoise(float x, float y, float z);

        float Get3DFractalNoise(float x, float y, float z, int octaves, float persistence = 0.5f, float lacunarity = 2.0f);
    }
}