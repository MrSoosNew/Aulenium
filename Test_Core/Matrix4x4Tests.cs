using Math.Matrix;
using Math.Utilities;
using Math.Vector;

namespace Math_Test
{
    [TestClass]
    public class Matrix4x4Tests
    {
        [TestMethod]
        public void Identity_Multiply_ReturnsSame()
        {
            var m = new Matrix4x4(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16);
            var result = m * Matrix4x4.Identity;

            Assert.AreEqual(m, result);
        }

        [TestMethod]
        public void Inverse_Multiply_ReturnsIdentity()
        {
            var m = Matrix4x4.CreateTranslation(new Vector3(10, 20, 30)) * Matrix4x4.CreateScale(new Vector3(2, 2, 2));
            var inv = m.Inverse();
            var result = m * inv;

            Assert.AreEqual(1f, result.M11, 0.001f);
            Assert.AreEqual(1f, result.M22, 0.001f);
            Assert.AreEqual(1f, result.M33, 0.001f);
            Assert.AreEqual(1f, result.M44, 0.001f);
            Assert.AreEqual(0f, result.M12, 0.001f);
        }

        [TestMethod]
        public void Transpose_Twice_ReturnsSame()
        {
            var m = new Matrix4x4(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16);
            var result = m.Transpose().Transpose();

            Assert.AreEqual(m, result);
        }

        [TestMethod]
        public void Determinant_Identity_ReturnsOne()
        {
            Assert.AreEqual(1f, Matrix4x4.Identity.Determinant(), 0.001f);
        }

        [TestMethod]
        public void CreateTranslation_Zero_ReturnsIdentity()
        {
            var m = Matrix4x4.CreateTranslation(Vector3.Zero);

            Assert.AreEqual(Matrix4x4.Identity, m);
        }

        [TestMethod]
        public void CreateScale_Uniform_ReturnsCorrect()
        {
            var m = Matrix4x4.CreateScale(new Vector3(3f, 3f, 3f));

            Assert.AreEqual(3f, m.M11, 0.001f);
            Assert.AreEqual(3f, m.M22, 0.001f);
            Assert.AreEqual(3f, m.M33, 0.001f);
            Assert.AreEqual(1f, m.M44, 0.001f);
        }

        [TestMethod]
        public void CreateRotationX_ZeroAngle_ReturnsIdentity()
        {
            var m = Matrix4x4.CreateRotationX(0f);

            Assert.AreEqual(Matrix4x4.Identity, m);
        }

        [TestMethod]
        public void TransformPosition_Identity_ReturnsSame()
        {
            var v = new Vector3(1f, 2f, 3f);
            var result = Matrix4x4.Identity.TransformPosition(v);

            Assert.AreEqual(v, result);
        }

        [TestMethod]
        public void TransformDirection_Identity_ReturnsSame()
        {
            var v = new Vector3(1f, 2f, 3f);
            var result = Matrix4x4.Identity.TransformDirection(v);

            Assert.AreEqual(v, result);
        }

        [TestMethod]
        public void CreatePerspective_Standard_ReturnsCorrectM33()
        {
            var m = Matrix4x4.CreatePerspective(MathUtils.PIOver2, 1f, 1f, 100f);

            Assert.AreEqual(-1.0101f, m.M33, 0.001f);
            Assert.AreEqual(-1f, m.M34, 0.001f);
            Assert.AreEqual(-1.0101f, m.M43, 0.001f);
            Assert.AreEqual(0f, m.M44, 0.001f);
        }

        [TestMethod]
        public void CreateLookAt_Standard_ReturnsNonZero()
        {
            var eye = new Vector3(0, 0, 10);
            var target = Vector3.Zero;
            var up = Vector3.UnitY;

            var m = Matrix4x4.CreateLookAt(eye, target, up);

            Assert.AreNotEqual(Matrix4x4.Zero, m);
            Assert.AreNotEqual(Matrix4x4.Identity, m);
        }
    }
}
