using Math.Color;

namespace Math_Test
{
    [TestClass]
    public class ColorHDRTests
    {
        [TestMethod]
        public void StaticProperties_HaveCorrectValues()
        {
            Assert.AreEqual(1f, ColorHDR.White.R, 0.001f);
            Assert.AreEqual(0f, ColorHDR.Black.R, 0.001f);
            Assert.AreEqual(1f, ColorHDR.Red.R, 0.001f);
        }

        [TestMethod]
        public void ToColor32_ClampsNegativeAndHighValues()
        {
            var hdr = new ColorHDR(-0.5f, 0.5f, 1.5f, 1f);
            var result = hdr.ToColor32();

            Assert.AreEqual(0, result.R);
            Assert.AreEqual(127, result.G);
            Assert.AreEqual(255, result.B);
            Assert.AreEqual(255, result.A);
        }

        [TestMethod]
        public void ToVector4_ReturnsDirectFloatValues()
        {
            var color = ColorHDR.Red;
            var result = color.ToVector4();

            Assert.AreEqual(1f, result.X, 0.001f);
            Assert.AreEqual(0f, result.Y, 0.001f);
            Assert.AreEqual(0f, result.Z, 0.001f);
            Assert.AreEqual(1f, result.W, 0.001f);
        }

        [TestMethod]
        public void FromColor32_ReturnsNormalizedValues()
        {
            var color32 = new Color32(255, 128, 0, 255);
            var result = ColorHDR.FromColor32(color32);

            Assert.AreEqual(1f, result.R, 0.001f);
            Assert.AreEqual(0.502f, result.G, 0.001f);
            Assert.AreEqual(0f, result.B, 0.001f);
        }
    }
}