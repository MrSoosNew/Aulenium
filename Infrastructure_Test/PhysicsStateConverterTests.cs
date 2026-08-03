using Core.ECS.Components;
using Infrastructure.Converters;
using Math.Vector;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class PhysicsStateConverterTests
    {
        private readonly PhysicsStateConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("PhysicsState", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["PredictedPosition"] = "1 2 3",
                ["PredictedRotation"] = "0 0 0 1",
                ["GroundNormal"] = "0 1 0",
                ["IsGrounded"] = "True"
            };
            var component = (PhysicsState)converter.Deserialize(data);

            Assert.AreEqual(new Vector3(1, 2, 3), component.PredictedPosition);
            Assert.AreEqual(Quaternion.Identity, component.PredictedRotation);
            Assert.AreEqual(new Vector3(0, 1, 0), component.GroundNormal);
            Assert.IsTrue(component.IsGrounded);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new PhysicsState
            {
                PredictedPosition = new Vector3(1, 2, 3),
                PredictedRotation = Quaternion.Identity,
                GroundNormal = new Vector3(0, 1, 0),
                IsGrounded = true
            };
            var data = converter.Serialize(component);

            Assert.AreEqual("1 2 3", data["PredictedPosition"]);
            Assert.AreEqual("0 0 0 1", data["PredictedRotation"]);
            Assert.AreEqual("0 1 0", data["GroundNormal"]);
            Assert.AreEqual("True", data["IsGrounded"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new PhysicsState
            {
                PredictedPosition = new Vector3(1, 2, 3),
                PredictedRotation = Quaternion.Identity,
                GroundNormal = new Vector3(0, 1, 0),
                IsGrounded = true
            };
            var data = converter.Serialize(original);
            var deserialized = (PhysicsState)converter.Deserialize(data);

            Assert.AreEqual(original.PredictedPosition, deserialized.PredictedPosition);
            Assert.AreEqual(original.PredictedRotation, deserialized.PredictedRotation);
            Assert.AreEqual(original.GroundNormal, deserialized.GroundNormal);
            Assert.AreEqual(original.IsGrounded, deserialized.IsGrounded);
        }
    }
}