using Core.ECS.Components;
using Infrastructure.Converters;
using Math.Vector;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class FluidConverterTests
    {
        private readonly FluidConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("Fluid", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["Density"] = "1000",
                ["Flow"] = "1 2 3",
                ["Drag"] = "0.5"
            };
            var component = (Fluid)converter.Deserialize(data);

            Assert.AreEqual(1000f, component.Density);
            Assert.AreEqual(new Vector3(1, 2, 3), component.Flow);
            Assert.AreEqual(0.5f, component.Drag);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new Fluid { Density = 1000f, Flow = new Vector3(1, 2, 3), Drag = 0.5f };
            var data = converter.Serialize(component);

            Assert.AreEqual("1000", data["Density"]);
            Assert.AreEqual("1 2 3", data["Flow"]);
            Assert.AreEqual("0.5", data["Drag"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new Fluid { Density = 1000f, Flow = new Vector3(1, 2, 3), Drag = 0.5f };
            var data = converter.Serialize(original);
            var deserialized = (Fluid)converter.Deserialize(data);

            Assert.AreEqual(original.Density, deserialized.Density);
            Assert.AreEqual(original.Flow, deserialized.Flow);
            Assert.AreEqual(original.Drag, deserialized.Drag);
        }
    }
}