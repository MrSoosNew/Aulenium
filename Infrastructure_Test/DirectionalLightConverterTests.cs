using Core.ECS.Components;
using Infrastructure.Converters;
using Math.Color;
using Math.Vector;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class DirectionalLightConverterTests
    {
        private readonly DirectionalLightConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("DirectionalLight", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["Color"] = "1 1 1 1",
                ["Direction"] = "0 -1 0",
                ["Intensity"] = "5",
                ["Scale"] = "2",
                ["Range"] = "100",
                ["Version"] = "1"
            };
            var component = (DirectionalLight)converter.Deserialize(data);

            Assert.AreEqual(ColorHDR.White, component.Color);
            Assert.AreEqual(new Vector3(0, -1, 0), component.Direction);
            Assert.AreEqual(5f, component.Intensity);
            Assert.AreEqual(2f, component.Scale);
            Assert.AreEqual(100f, component.Range);
            Assert.AreEqual(1u, component.Version);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new DirectionalLight(ColorHDR.White, new Vector3(0, -1, 0), 5f, 2f, 100f) { Version = 1 };
            var data = converter.Serialize(component);

            Assert.AreEqual("1 1 1 1", data["Color"]);
            Assert.AreEqual("0 -1 0", data["Direction"]);
            Assert.AreEqual("5", data["Intensity"]);
            Assert.AreEqual("2", data["Scale"]);
            Assert.AreEqual("100", data["Range"]);
            Assert.AreEqual("1", data["Version"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new DirectionalLight(ColorHDR.White, new Vector3(0, -1, 0), 5f, 2f, 100f) { Version = 1 };
            var data = converter.Serialize(original);
            var deserialized = (DirectionalLight)converter.Deserialize(data);

            Assert.AreEqual(original.Color, deserialized.Color);
            Assert.AreEqual(original.Direction, deserialized.Direction);
            Assert.AreEqual(original.Intensity, deserialized.Intensity);
            Assert.AreEqual(original.Scale, deserialized.Scale);
            Assert.AreEqual(original.Range, deserialized.Range);
            Assert.AreEqual(original.Version, deserialized.Version);
        }
    }
}