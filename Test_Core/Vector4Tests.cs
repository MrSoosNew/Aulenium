using Math.Vector;

namespace Math_Test
{
    [TestClass]
    public class Vector4Tests
    {
        [TestMethod]
        public void Length_KnownVector_ReturnsCorrect()
        {
            var v = new Vector4(2f, 2f, 2f, 2f);

            Assert.AreEqual(4f, v.Length(), 0.001f);
        }

        [TestMethod]
        public void Normalized_HomogeneousVector_LengthEqualsOne()
        {
            var v = new Vector4(1f, 2f, 2f, 0f);
            var result = v.Normalized();

            Assert.AreEqual(1f, result.Length(), 0.001f);
        }

        [TestMethod]
        public void DotProduct_OrthogonalVectors_ReturnsZero()
        {
            var a = Vector4.UnitX;
            var b = Vector4.UnitY;

            Assert.AreEqual(0f, Vector4.Dot(a, b), 0.001f);
        }

        [TestMethod]
        public void DotProduct_AllComponents_ReturnsSumOfProducts()
        {
            var a = new Vector4(1f, 2f, 3f, 4f);
            var b = new Vector4(5f, 6f, 7f, 8f);

            // 1*5 + 2*6 + 3*7 + 4*8 = 5 + 12 + 21 + 32 = 70
            Assert.AreEqual(70f, Vector4.Dot(a, b), 0.001f);
        }

        [TestMethod]
        public void CrossProduct_ThreeVectors_ReturnsPerpendicular()
        {
            var a = Vector4.UnitX;
            var b = Vector4.UnitY;
            var c = Vector4.UnitZ;

            var result = Vector4.Cross(a, b, c);

            Assert.AreEqual(0f, Vector4.Dot(result, a), 0.001f);
            Assert.AreEqual(0f, Vector4.Dot(result, b), 0.001f);
            Assert.AreEqual(0f, Vector4.Dot(result, c), 0.001f);
        }

        [TestMethod]
        public void Lerp_Endpoints_ReturnsCorrectValues()
        {
            var a = new Vector4(0f, 0f, 0f, 0f);
            var b = new Vector4(10f, 20f, 30f, 40f);

            Assert.AreEqual(a, Vector4.Lerp(a, b, 0f));
            Assert.AreEqual(b, Vector4.Lerp(a, b, 1f));
        }

        [TestMethod]
        public void Lerp_Midpoint_ReturnsAverage()
        {
            var a = new Vector4(0f, 0f, 0f, 0f);
            var b = new Vector4(2f, 4f, 6f, 8f);

            var result = Vector4.Lerp(a, b, 0.5f);

            Assert.AreEqual(1f, result.X, 0.001f);
            Assert.AreEqual(2f, result.Y, 0.001f);
            Assert.AreEqual(3f, result.Z, 0.001f);
            Assert.AreEqual(4f, result.W, 0.001f);
        }

        [TestMethod]
        public void Distance_IdenticalPoints_ReturnsZero()
        {
            var a = new Vector4(5f, 5f, 5f, 5f);
            var b = new Vector4(5f, 5f, 5f, 5f);

            Assert.AreEqual(0f, Vector4.Distance(a, b), 0.001f);
        }

        [TestMethod]
        public void Division_ByZero_ReturnsZero()
        {
            var v = new Vector4(5f, 10f, 15f, 20f);
            var result = v / 0f;

            Assert.AreEqual(Vector4.Zero, result);
        }
    }
}