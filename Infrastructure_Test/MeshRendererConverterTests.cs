using Core.ECS.Components;
using Infrastructure.Converters;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class MeshRendererConverterTests
    {
        private readonly MeshRendererConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("MeshRenderer", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["MeshKey"] = "10",
                ["MaterialKey"] = "20",
                ["Version"] = "5"
            };
            var component = (MeshRenderer)converter.Deserialize(data);

            Assert.AreEqual("10", component.MeshKey);
            Assert.AreEqual("20", component.MaterialKey);
            Assert.AreEqual(5u, component.Version);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new MeshRenderer("10", "20") { Version = 5 };
            var data = converter.Serialize(component);

            Assert.AreEqual("10", data["MeshKey"]);
            Assert.AreEqual("20", data["MaterialKey"]);
            Assert.AreEqual("5", data["Version"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new MeshRenderer("10", "20") { Version = 5 };
            var data = converter.Serialize(original);
            var deserialized = (MeshRenderer)converter.Deserialize(data);

            Assert.AreEqual(original.MeshKey, deserialized.MeshKey);
            Assert.AreEqual(original.MaterialKey, deserialized.MaterialKey);
            Assert.AreEqual(original.Version, deserialized.Version);
        }
    }
}