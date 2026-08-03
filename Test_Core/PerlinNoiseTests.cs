using Math.Noise;
using Math.Utilities;

namespace Math_Test
{
    [TestClass]
    public class NoiseTests
    {
        private PerlinNoise noise2D;
        private PerlinNoise noise3D;

        [TestInitialize]
        public void Setup()
        {
            noise2D = new PerlinNoise(12345);
            noise3D = new PerlinNoise(12345);
        }

        [TestMethod]
        public void Get2DNoise_IntegerCoordinates_ReturnsZero()
        {
            Assert.AreEqual(0f, noise2D.Get2DNoise(0f, 0f), 0.001f);
            Assert.AreEqual(0f, noise2D.Get2DNoise(5f, -2f), 0.001f);
            Assert.AreEqual(0f, noise2D.Get2DNoise(100f, 100f), 0.001f);
        }

        [TestMethod]
        public void Get3DNoise_IntegerCoordinates_ReturnsZero()
        {
            Assert.AreEqual(0f, noise3D.Get3DNoise(0f, 0f, 0f), 0.001f);
            Assert.AreEqual(0f, noise3D.Get3DNoise(1f, 2f, 3f), 0.001f);
            Assert.AreEqual(0f, noise3D.Get3DNoise(-5f, 10f, -15f), 0.001f);
        }

        [TestMethod]
        public void Get2DNoise_StaysWithinReasonableBounds()
        {
            float min = float.MaxValue, max = float.MinValue;

            for (int x = -10; x < 10; x++)
            {
                for (int y = -10; y < 10; y++)
                {
                    float val = noise2D.Get2DNoise(x + 0.5f, y + 0.5f);
                    if (val < min) min = val;
                    if (val > max) max = val;
                }
            }

            Assert.IsTrue(min >= -1.5f, $"2D Noise min {min} is out of bounds");
            Assert.IsTrue(max <= 1.5f, $"2D Noise max {max} is out of bounds");
        }

        [TestMethod]
        public void SameSeed_ReturnsSameValues()
        {
            var noiseA = new PerlinNoise(99);
            var noiseB = new PerlinNoise(99);

            Assert.AreEqual(noiseA.Get2DNoise(0.123f, 0.456f), noiseB.Get2DNoise(0.123f, 0.456f));
        }

        [TestMethod]
        public void DifferentSeeds_ReturnsDifferentValues()
        {
            var noiseA = new PerlinNoise(1);
            var noiseB = new PerlinNoise(10);

            Assert.AreNotEqual(noiseA.Get3DNoise(0.5f, 0.5f, 0.5f), noiseB.Get3DNoise(0.5f, 0.5f, 0.5f));
        }

        [TestMethod]
        public void DifferentSeeds_ReturnsAverageDifferentValues()
        {
            var noiseA = new PerlinNoise(1);
            var noiseB = new PerlinNoise(2);

            int differentCount = 0;
            int totalTests = 0;

            for (int x = 0; x < 5; x++)
            {
                for (int y = 0; y < 5; y++)
                {
                    for (int z = 0; z < 5; z++)
                    {
                        float valA = noiseA.Get3DNoise(x + 0.5f, y + 0.5f, z + 0.5f);
                        float valB = noiseB.Get3DNoise(x + 0.5f, y + 0.5f, z + 0.5f);

                        if (MathUtils.Abs(valA - valB) > 0.001f)
                            differentCount++;

                        totalTests++;
                    }
                }
            }

            Assert.IsGreaterThan(totalTests * 0.5f, differentCount, $"Too many similar values: {differentCount}/{totalTests}");
        }

        [TestMethod]
        public void FractalNoise_StaysWithinBounds()
        {
            float val = noise2D.Get2DFractalNoise(0.5f, 0.5f, 4, 0.5f, 2.0f);

            Assert.IsTrue(val >= -1.5f && val <= 1.5f);
        }

        [TestMethod]
        public void FractalNoise_OneOctave_EqualsStandardNoise()
        {
            float standard = noise3D.Get3DNoise(0.7f, 0.3f, 0.9f);
            float fractal = noise3D.Get3DFractalNoise(0.7f, 0.3f, 0.9f, 1, 0.5f, 2.0f);

            Assert.AreEqual(standard, fractal, 0.001f);
        }
    }
}