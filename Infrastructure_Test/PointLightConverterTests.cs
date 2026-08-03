using Core.ECS.Components;
using Infrastructure.Converters;
using Math.Color;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class PointLightConverterTests
    {
        private readonly PointLightConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("PointLight", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["Color"] = "1 0.5 0.2 1",
                ["Intensity"] = "10",
                ["Range"] = "50",
                ["Version"] = "3"
            };
            var component = (PointLight)converter.Deserialize(data);

            Assert.AreEqual(new ColorHDR(1, 0.5f, 0.2f, 1), component.Color);
            Assert.AreEqual(10f, component.Intensity);
            Assert.AreEqual(50f, component.Range);
            Assert.AreEqual(3u, component.Version);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new PointLight(new ColorHDR(1, 0.5f, 0.2f, 1), 10f, 50f) { Version = 3 };
            var data = converter.Serialize(component);

            Assert.AreEqual("1 0.5 0.2 1", data["Color"]);
            Assert.AreEqual("10", data["Intensity"]);
            Assert.AreEqual("50", data["Range"]);
            Assert.AreEqual("3", data["Version"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new PointLight(new ColorHDR(1, 0.5f, 0.2f, 1), 10f, 50f) { Version = 3 };
            var data = converter.Serialize(original);
            var deserialized = (PointLight)converter.Deserialize(data);

            Assert.AreEqual(original.Color, deserialized.Color);
            Assert.AreEqual(original.Intensity, deserialized.Intensity);
            Assert.AreEqual(original.Range, deserialized.Range);
            Assert.AreEqual(original.Version, deserialized.Version);
        }
    }
}