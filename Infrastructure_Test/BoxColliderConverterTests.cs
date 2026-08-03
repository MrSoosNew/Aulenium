using Core.ECS.Components;
using Infrastructure.Converters;
using Math.Vector;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class BoxColliderConverterTests
    {
        private readonly BoxColliderConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("BoxCollider", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["Center"] = "1 2 3",
                ["Size"] = "4 5 6",
                ["Margin"] = "0.05"
            };
            var component = (BoxCollider)converter.Deserialize(data);

            Assert.AreEqual(new Vector3(1, 2, 3), component.Center);
            Assert.AreEqual(new Vector3(4, 5, 6), component.Size);
            Assert.AreEqual(0.05f, component.Margin);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new BoxCollider(new Vector3(4, 5, 6), new Vector3(1, 2, 3), 0.05f);
            var data = converter.Serialize(component);

            Assert.AreEqual("1 2 3", data["Center"]);
            Assert.AreEqual("4 5 6", data["Size"]);
            Assert.AreEqual("0.05", data["Margin"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new BoxCollider(new Vector3(4, 5, 6), new Vector3(1, 2, 3), 0.05f);
            var data = converter.Serialize(original);
            var deserialized = (BoxCollider)converter.Deserialize(data);

            Assert.AreEqual(original.Center, deserialized.Center);
            Assert.AreEqual(original.Size, deserialized.Size);
            Assert.AreEqual(original.Margin, deserialized.Margin);
        }
    }
}