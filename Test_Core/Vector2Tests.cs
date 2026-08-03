using Math.Vector;

namespace Math_Test
{
    [TestClass]
    public class Vector2Tests
    {
        [TestMethod]
        public void Length_KnownVector_ReturnsCorrect()
        {
            var v = new Vector2(2f, 0f);

            Assert.AreEqual(2f, v.Length(), 0.001f);
        }

        [TestMethod]
        public void Normalized_UnitVector_ReturnsSame()
        {
            var v = new Vector2(1f, 0f);
            var result = v.Normalized();

            Assert.AreEqual(1f, result.X, 0.001f);
            Assert.AreEqual(0f, result.Y, 0.001f);
        }

        [TestMethod]
        public void Normalized_ArbitraryVector_LengthEqualsOne()
        {
            var v = new Vector2(3f, 4f);
            var result = v.Normalized();

            Assert.AreEqual(1f, result.Length(), 0.001f);
        }

        [TestMethod]
        public void Normalized_ZeroVector_ReturnsZero()
        {
            var v = Vector2.Zero;
            var result = v.Normalized();

            Assert.AreEqual(Vector2.Zero, result);
        }

        [TestMethod]
        public void DotProduct_PerpendicularVectors_ReturnsZero()
        {
            var a = new Vector2(1f, 0f);
            var b = new Vector2(0f, 1f);

            Assert.AreEqual(0f, Vector2.Dot(a, b), 0.001f);
        }

        [TestMethod]
        public void DotProduct_ParallelVectors_ReturnsProductOfLengths()
        {
            var a = new Vector2(2f, 0f);
            var b = new Vector2(3f, 0f);

            Assert.AreEqual(6f, Vector2.Dot(a, b), 0.001f);
        }

        [TestMethod]
        public void CrossProduct_ReturnsScalar()
        {
            var a = new Vector2(1f, 0f);
            var b = new Vector2(0f, 1f);

            Assert.AreEqual(1f, Vector2.Cross(a, b), 0.001f);
        }

        [TestMethod]
        public void Lerp_Midpoint_ReturnsAverage()
        {
            var a = new Vector2(0f, 0f);
            var b = new Vector2(2f, 4f);

            var result = Vector2.Lerp(a, b, 0.5f);

            Assert.AreEqual(1f, result.X, 0.001f);
            Assert.AreEqual(2f, result.Y, 0.001f);
        }

        [TestMethod]
        public void Distance_IdenticalPoints_ReturnsZero()
        {
            var a = new Vector2(5f, 5f);
            var b = new Vector2(5f, 5f);

            Assert.AreEqual(0f, Vector2.Distance(a, b), 0.001f);
        }

        [TestMethod]
        public void Division_ByZero_ReturnsZero()
        {
            var v = new Vector2(5f, 10f);
            var result = v / 0f;

            Assert.AreEqual(Vector2.Zero, result);
        }
    }
}