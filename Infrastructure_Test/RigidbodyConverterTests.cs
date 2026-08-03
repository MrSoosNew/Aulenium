using Core.ECS.Components;
using Infrastructure.Converters;
using Math.Vector;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class RigidbodyConverterTests
    {
        private readonly RigidbodyConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("Rigidbody", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["Mass"] = "10",
                ["Velocity"] = "1 2 3",
                ["AngularVelocity"] = "0.1 0.2 0.3"
            };
            var component = (Rigidbody)converter.Deserialize(data);

            Assert.AreEqual(10f, component.Mass);
            Assert.AreEqual(new Vector3(1, 2, 3), component.Velocity);
            Assert.AreEqual(new Vector3(0.1f, 0.2f, 0.3f), component.AngularVelocity);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new Rigidbody(10f, new Vector3(1, 2, 3), new Vector3(0.1f, 0.2f, 0.3f));
            var data = converter.Serialize(component);

            Assert.AreEqual("10", data["Mass"]);
            Assert.AreEqual("1 2 3", data["Velocity"]);
            Assert.AreEqual("0.1 0.2 0.3", data["AngularVelocity"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new Rigidbody(10f, new Vector3(1, 2, 3), new Vector3(0.1f, 0.2f, 0.3f));
            var data = converter.Serialize(original);
            var deserialized = (Rigidbody)converter.Deserialize(data);

            Assert.AreEqual(original.Mass, deserialized.Mass);
            Assert.AreEqual(original.Velocity, deserialized.Velocity);
            Assert.AreEqual(original.AngularVelocity, deserialized.AngularVelocity);
        }
    }
}