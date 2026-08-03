using Core.ECS.Components;
using Infrastructure.Converters;
using Math.Vector;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class SphereColliderConverterTests
    {
        private readonly SphereColliderConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("SphereCollider", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["Center"] = "1 2 3",
                ["Radius"] = "5"
            };
            var component = (SphereCollider)converter.Deserialize(data);

            Assert.AreEqual(new Vector3(1, 2, 3), component.Center);
            Assert.AreEqual(5f, component.Radius);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new SphereCollider(5f, new Vector3(1, 2, 3));
            var data = converter.Serialize(component);

            Assert.AreEqual("1 2 3", data["Center"]);
            Assert.AreEqual("5", data["Radius"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new SphereCollider(5f, new Vector3(1, 2, 3));
            var data = converter.Serialize(original);
            var deserialized = (SphereCollider)converter.Deserialize(data);

            Assert.AreEqual(original.Center, deserialized.Center);
            Assert.AreEqual(original.Radius, deserialized.Radius);
        }
    }
}