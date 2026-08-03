using Math.Matrix;
using Math.Vector;

namespace Math_Test
{
    [TestClass]
    public class Matrix3x3Tests
    {
        [TestMethod]
        public void Identity_Multiply_ReturnsSame()
        {
            var m = new Matrix3x3(1, 2, 3, 4, 5, 6, 7, 8, 9);
            var result = m * Matrix3x3.Identity;

            Assert.AreEqual(m, result);
        }

        [TestMethod]
        public void Inverse_Multiply_ReturnsIdentity()
        {
            var m = new Matrix3x3(1, 2, 3, 0, 1, 4, 5, 6, 0);
            var inv = m.Inverse();
            var result = m * inv;

            Assert.AreEqual(Matrix3x3.Identity, result);
        }

        [TestMethod]
        public void Transpose_Twice_ReturnsSame()
        {
            var m = new Matrix3x3(1, 2, 3, 4, 5, 6, 7, 8, 9);
            var result = m.Transpose().Transpose();

            Assert.AreEqual(m, result);
        }

        [TestMethod]
        public void Determinant_Identity_ReturnsOne()
        {
            Assert.AreEqual(1f, Matrix3x3.Identity.Determinant(), 0.001f);
        }

        [TestMethod]
        public void Determinant_SingularMatrix_ReturnsZero()
        {
            var m = new Matrix3x3(1, 2, 3, 1, 2, 3, 7, 8, 9);

            Assert.AreEqual(0f, m.Determinant(), 0.001f);
        }

        [TestMethod]
        public void CreateRotationX_ZeroAngle_ReturnsIdentity()
        {
            var m = Matrix3x3.CreateRotationX(0f);

            Assert.AreEqual(Matrix3x3.Identity, m);
        }

        [TestMethod]
        public void CreateScale_Uniform_ReturnsCorrect()
        {
            var m = Matrix3x3.CreateScale(new Vector3(2f, 2f, 2f));

            Assert.AreEqual(2f, m.M11, 0.001f);
            Assert.AreEqual(2f, m.M22, 0.001f);
            Assert.AreEqual(2f, m.M33, 0.001f);
            Assert.AreEqual(0f, m.M12, 0.001f);
        }

        [TestMethod]
        public void Multiply_Vector3_Identity_ReturnsSame()
        {
            var v = new Vector3(1f, 2f, 3f);
            var result = Matrix3x3.Identity * v;

            Assert.AreEqual(v, result);
        }
    }
}
