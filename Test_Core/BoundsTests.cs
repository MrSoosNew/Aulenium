using Math.Bound;
using Math.Vector;

namespace Math_Test
{
    [TestClass]
    public class BoundsTests
    {
        [TestMethod]
        public void Center_CalculatedCorrectly()
        {
            var bounds = new Bounds(new Vector3(-1, -1, -1), new Vector3(1, 1, 1));

            Assert.AreEqual(Vector3.Zero, bounds.Center);
        }

        [TestMethod]
        public void Size_CalculatedCorrectly()
        {
            var bounds = new Bounds(new Vector3(-2, 0, 0), new Vector3(2, 4, 2));

            Assert.AreEqual(new Vector3(4, 4, 2), bounds.Size);
        }

        [TestMethod]
        public void Contains_PointInside_ReturnsTrue()
        {
            var bounds = new Bounds(Vector3.Zero, Vector3.One);

            Assert.IsTrue(bounds.Contains(new Vector3(0.5f, 0.5f, 0.5f)));
        }

        [TestMethod]
        public void Contains_PointOutside_ReturnsFalse()
        {
            var bounds = new Bounds(Vector3.Zero, Vector3.One);

            Assert.IsFalse(bounds.Contains(new Vector3(2f, 2f, 2f)));
        }

        [TestMethod]
        public void Intersects_Overlapping_ReturnsTrue()
        {
            var a = new Bounds(Vector3.Zero, new Vector3(2, 2, 2));
            var b = new Bounds(new Vector3(1, 1, 1), new Vector3(3, 3, 3));

            Assert.IsTrue(a.Intersects(b));
        }

        [TestMethod]
        public void Intersects_Separated_ReturnsFalse()
        {
            var a = new Bounds(Vector3.Zero, Vector3.One);
            var b = new Bounds(new Vector3(5, 5, 5), new Vector3(6, 6, 6));

            Assert.IsFalse(a.Intersects(b));
        }

        [TestMethod]
        public void Encapsulate_ExpandsBounds()
        {
            var bounds = new Bounds(Vector3.Zero, Vector3.One);
            var expanded = bounds.EncapsulatePoint(new Vector3(5, 5, 5));

            Assert.AreEqual(new Vector3(5, 5, 5), expanded.Max);
            Assert.AreEqual(Vector3.Zero, expanded.Min);
        }

        [TestMethod]
        public void Expand_IncreasesSize()
        {
            var bounds = new Bounds(Vector3.Zero, Vector3.One);
            var expanded = bounds.ExpandWithAmount(1f);

            Assert.AreEqual(new Vector3(-1, -1, -1), expanded.Min);
            Assert.AreEqual(new Vector3(2, 2, 2), expanded.Max);
        }
    }
}
