using Math.Vector;

namespace Math_Test
{
    [TestClass]
    public class Vector3Tests
    {
        [TestMethod]
        public void Length_KnownVector_ReturnsCorrect()
        {
            var v = new Vector3(1f, 2f, 2f);

            Assert.AreEqual(3f, v.Length(), 0.001f);
        }

        [TestMethod]
        public void Normalized_ArbitraryVector_LengthEqualsOne()
        {
            var v = new Vector3(1f, 2f, 2f);
            var result = v.Normalized();

            Assert.AreEqual(1f, result.Length(), 0.001f);
        }

        [TestMethod]
        public void DotProduct_OrthogonalVectors_ReturnsZero()
        {
            var a = Vector3.UnitX;
            var b = Vector3.UnitY;

            Assert.AreEqual(0f, Vector3.Dot(a, b), 0.001f);
        }

        [TestMethod]
        public void CrossProduct_StandardBasis_ReturnsThirdAxis()
        {
            var a = Vector3.UnitX;
            var b = Vector3.UnitY;
            var result = Vector3.Cross(a, b);

            Assert.AreEqual(0f, result.X, 0.001f);
            Assert.AreEqual(0f, result.Y, 0.001f);
            Assert.AreEqual(1f, result.Z, 0.001f);
        }

        [TestMethod]
        public void CrossProduct_AntiCommutative()
        {
            var a = new Vector3(1f, 2f, 3f);
            var b = new Vector3(4f, 5f, 6f);

            var ab = Vector3.Cross(a, b);
            var ba = Vector3.Cross(b, a);

            Assert.AreEqual(-ab.X, ba.X, 0.001f);
            Assert.AreEqual(-ab.Y, ba.Y, 0.001f);
            Assert.AreEqual(-ab.Z, ba.Z, 0.001f);
        }

        [TestMethod]
        public void CrossProduct_ParallelVectors_ReturnsZero()
        {
            var a = new Vector3(2f, 0f, 0f);
            var b = new Vector3(5f, 0f, 0f);
            var result = Vector3.Cross(a, b);

            Assert.AreEqual(0f, result.Length(), 0.001f);
        }

        [TestMethod]
        public void Lerp_Endpoints_ReturnsCorrectValues()
        {
            var a = new Vector3(0f, 0f, 0f);
            var b = new Vector3(10f, 20f, 30f);

            Assert.AreEqual(a, Vector3.Lerp(a, b, 0f));
            Assert.AreEqual(b, Vector3.Lerp(a, b, 1f));
        }

        [TestMethod]
        public void Distance_PythagoreanTriple_ReturnsCorrect()
        {
            var a = Vector3.Zero;
            var b = new Vector3(3f, 4f, 0f);

            Assert.AreEqual(5f, Vector3.Distance(a, b), 0.001f);
        }

        [TestMethod]
        public void Multiplication_Scalar_Commutative()
        {
            var v = new Vector3(2f, 3f, 4f);
            float s = 2.5f;

            var result1 = v * s;
            var result2 = s * v;

            Assert.AreEqual(result1, result2);
        }

        [TestMethod]
        public void Distance_IdenticalPoints_ReturnsZero()
        {
            var a = new Vector3(5f, 5f, 5f);
            var b = new Vector3(5f, 5f, 5f);

            Assert.AreEqual(0f, Vector3.Distance(a, b), 0.001f);
        }

        [TestMethod]
        public void Division_ByZero_ReturnsZero()
        {
            var v = new Vector3(5f, 10f, 15f);
            var result = v / 0f;

            Assert.AreEqual(Vector3.Zero, result);
        }
    }
}