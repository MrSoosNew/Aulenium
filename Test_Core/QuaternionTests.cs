using Math.Utilities;
using Math.Vector;

namespace Math_Test
{
    [TestClass]
    public class QuaternionTests
    {
        [TestMethod]
        public void Rotate_90DegreesAroundY_ReturnsCorrect()
        {
            var q = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathUtils.PIOver2);
            var v = Vector3.UnitX;

            var result = q.RotateVector(v);

            Assert.AreEqual(0f, result.X, 0.001f);
            Assert.AreEqual(0f, result.Y, 0.001f);
            Assert.AreEqual(-1f, result.Z, 0.001f);
        }

        [TestMethod]
        public void Identity_Multiply_ReturnsSame()
        {
            var q = new Quaternion(1, 2, 3, 4).Normalized();
            var result = q * Quaternion.Identity;

            Assert.AreEqual(q, result);
        }

        [TestMethod]
        public void Length_Identity_ReturnsOne()
        {
            Assert.AreEqual(1f, Quaternion.Identity.Length(), 0.001f);
        }

        [TestMethod]
        public void Normalized_Zero_ReturnsIdentity()
        {
            Assert.AreEqual(Quaternion.Identity, Quaternion.Zero.Normalized());
        }

        [TestMethod]
        public void Inverse_Multiply_ReturnsIdentity()
        {
            var q = Quaternion.CreateFromAxisAngle(Vector3.UnitY, 1.5f);
            var inv = q.Inverse();
            var result = q * inv;

            Assert.AreEqual(1f, result.W, 0.001f);
            Assert.AreEqual(0f, result.X, 0.001f);
            Assert.AreEqual(0f, result.Y, 0.001f);
            Assert.AreEqual(0f, result.Z, 0.001f);
        }

        [TestMethod]
        public void Multiply_IsNotCommutative()
        {
            var a = Quaternion.CreateFromAxisAngle(Vector3.UnitX, MathUtils.PIOver2);
            var b = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathUtils.PIOver2);

            var ab = a * b;
            var ba = b * a;

            Assert.AreNotEqual(ab, ba);
        }

        [TestMethod]
        public void Slerp_SameQuaternions_ReturnsSame()
        {
            var q = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, 1f);
            var result = Quaternion.Slerp(q, q, 0.5f);

            Assert.AreEqual(q, result);
        }

        [TestMethod]
        public void Slerp_StartPoint_ReturnsFirst()
        {
            var a = Quaternion.Identity;
            var b = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathUtils.PIOver2);

            Assert.AreEqual(a, Quaternion.Slerp(a, b, 0f));
        }

        [TestMethod]
        public void CreateFromAxisAngle_ZeroAngle_ReturnsIdentity()
        {
            var q = Quaternion.CreateFromAxisAngle(Vector3.UnitX, 0f);

            Assert.AreEqual(Quaternion.Identity, q);
        }

        [TestMethod]
        public void CreateFromYawPitchRoll_Zero_ReturnsIdentity()
        {
            var q = Quaternion.CreateFromYawPitchRoll(0f, 0f, 0f);

            Assert.AreEqual(Quaternion.Identity, q);
        }
    }
}
