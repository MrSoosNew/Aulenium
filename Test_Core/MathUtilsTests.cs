using Math.Utilities;

namespace Math_Test
{
    [TestClass]
    public class MathUtilsTests
    {
        [TestMethod]
        public void Clamp_InsideRange_ReturnsValue()
        {
            Assert.AreEqual(5f, MathUtils.Clamp(5f, 0f, 10f));
        }

        [TestMethod]
        public void Clamp_BelowMin_ReturnsMin()
        {
            Assert.AreEqual(0f, MathUtils.Clamp(-5f, 0f, 10f));
        }

        [TestMethod]
        public void Clamp_AboveMax_ReturnsMax()
        {
            Assert.AreEqual(10f, MathUtils.Clamp(15f, 0f, 10f));
        }

        [TestMethod]
        public void Lerp_TZero_ReturnsA()
        {
            Assert.AreEqual(0f, MathUtils.Lerp(0f, 10f, 0f));
        }

        [TestMethod]
        public void Lerp_TOne_ReturnsB()
        {
            Assert.AreEqual(10f, MathUtils.Lerp(0f, 10f, 1f));
        }

        [TestMethod]
        public void Lerp_TGreaterThanOne_ClampsToB()
        {
            Assert.AreEqual(10f, MathUtils.Lerp(0f, 10f, 2f));
        }

        [TestMethod]
        public void InverseLerp_Midpoint_ReturnsHalf()
        {
            Assert.AreEqual(0.5f, MathUtils.InverseLerp(0f, 10f, 5f), 0.001f);
        }

        [TestMethod]
        public void InverseLerp_DivisionByZero_ReturnsZero()
        {
            Assert.AreEqual(0f, MathUtils.InverseLerp(5f, 5f, 5f));
        }

        [TestMethod]
        public void InverseLerp_OutOfBounds_Clamps()
        {
            Assert.AreEqual(1f, MathUtils.InverseLerp(0f, 10f, 15f));
        }

        [TestMethod]
        public void SmoothStep_BelowMin_ReturnsZero()
        {
            Assert.AreEqual(0f, MathUtils.SmoothStep(0f, 10f, -5f));
        }

        [TestMethod]
        public void SmoothStep_AboveMax_ReturnsOne()
        {
            Assert.AreEqual(1f, MathUtils.SmoothStep(0f, 10f, 15f));
        }

        [TestMethod]
        public void SmoothStep_Middle_ReturnsSmoothValue()
        {
            Assert.AreEqual(0.5f, MathUtils.SmoothStep(0f, 1f, 0.5f), 0.001f);
        }

        [TestMethod]
        public void Floor_NegativeFraction_RoundsDown()
        {
            Assert.AreEqual(-1f, MathUtils.Floor(-0.5f));
        }

        [TestMethod]
        public void Cos_PIOver2_ReturnsZero()
        {
            Assert.AreEqual(0f, MathUtils.Cos(MathUtils.PIOver2), 0.001f);
        }

        [TestMethod]
        public void Sin_PI_ReturnsZero()
        {
            Assert.AreEqual(0f, MathUtils.Sin(MathUtils.PI), 0.001f);
        }
    }
}