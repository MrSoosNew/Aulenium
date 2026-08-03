using Core.ECS.Components;
using Infrastructure.Converters;
using Math.Matrix;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class WorldTransformConverterTests
    {
        private readonly WorldTransformConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("WorldTransform", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var matrix = Matrix4x4.Identity;
            var data = new Dictionary<string, string>
            {
                ["Matrix"] = "1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1"
            };
            var component = (WorldTransform)converter.Deserialize(data);

            Assert.AreEqual(matrix, component.Matrix);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new WorldTransform(Matrix4x4.Identity);
            var data = converter.Serialize(component);

            Assert.AreEqual("1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1", data["Matrix"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new WorldTransform(Matrix4x4.Identity);
            var data = converter.Serialize(original);
            var deserialized = (WorldTransform)converter.Deserialize(data);

            Assert.AreEqual(original.Matrix, deserialized.Matrix);
        }
    }
}