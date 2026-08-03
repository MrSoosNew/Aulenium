using Core.ECS.Components;
using Infrastructure.Converters;
using Math.Vector;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class TransformConverterTests
    {
        private readonly TransformConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("Transform", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["Position"] = "1 2 3",
                ["Rotation"] = "0 0 0 1",
                ["Scale"] = "1 1 1",
                ["Version"] = "5"
            };
            var component = (Transform)converter.Deserialize(data);

            Assert.AreEqual(new Vector3(1, 2, 3), component.Position);
            Assert.AreEqual(Quaternion.Identity, component.Rotation);
            Assert.AreEqual(new Vector3(1, 1, 1), component.Scale);
            Assert.AreEqual(5u, component.Version);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new Transform(new Vector3(1, 2, 3), Quaternion.Identity, new Vector3(1, 1, 1)) { Version = 5 };
            var data = converter.Serialize(component);

            Assert.AreEqual("1 2 3", data["Position"]);
            Assert.AreEqual("0 0 0 1", data["Rotation"]);
            Assert.AreEqual("1 1 1", data["Scale"]);
            Assert.AreEqual("5", data["Version"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new Transform(new Vector3(1, 2, 3), Quaternion.Identity, new Vector3(1, 1, 1)) { Version = 5 };
            var data = converter.Serialize(original);
            var deserialized = (Transform)converter.Deserialize(data);

            Assert.AreEqual(original.Position, deserialized.Position);
            Assert.AreEqual(original.Rotation, deserialized.Rotation);
            Assert.AreEqual(original.Scale, deserialized.Scale);
            Assert.AreEqual(original.Version, deserialized.Version);
        }
    }
}