using Math.Color;

namespace Math_Test
{
    [TestClass]
    public class Color32Tests
    {
        [TestMethod]
        public void StaticProperties_HaveCorrectValues()
        {
            Assert.AreEqual(255, Color32.White.R);
            Assert.AreEqual(0, Color32.Black.R);
            Assert.AreEqual(255, Color32.Red.R);
        }

        [TestMethod]
        public void ToColorHDR_ReturnsNormalizedValues()
        {
            var color = Color32.White;
            var result = color.ToColorHDR();

            Assert.AreEqual(1f, result.R, 0.001f);
            Assert.AreEqual(1f, result.G, 0.001f);
            Assert.AreEqual(1f, result.B, 0.001f);
        }

        [TestMethod]
        public void ToVector4_ReturnsDirectFloatValues()
        {
            var color = Color32.White;
            var result = color.ToVector4();

            Assert.AreEqual(255f, result.X, 0.001f);
            Assert.AreEqual(255f, result.Y, 0.001f);
            Assert.AreEqual(255f, result.Z, 0.001f);
            Assert.AreEqual(255f, result.W, 0.001f);
        }

        [TestMethod]
        public void FromColorHDR_ClampsValuesCorrectly()
        {
            var hdr = new ColorHDR(2f, 1.5f, -1f, 1f);
            var result = Color32.FromColorHDR(hdr);

            Assert.AreEqual(255, result.R);
            Assert.AreEqual(255, result.G);
            Assert.AreEqual(0, result.B);
            Assert.AreEqual(255, result.A);
        }
    }
}