using Core.ECS.Components;
using Infrastructure.Converters;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class CameraConverterTests
    {
        private readonly CameraConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("Camera", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["Fov"] = "60",
                ["NearPlane"] = "0.1",
                ["FarPlane"] = "1000",
                ["AspectRatio"] = "1.777"
            };
            var component = (Camera)converter.Deserialize(data);

            Assert.AreEqual(60f, component.Fov);
            Assert.AreEqual(0.1f, component.NearPlane);
            Assert.AreEqual(1000f, component.FarPlane);
            Assert.AreEqual(1.777f, component.AspectRatio);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new Camera { Fov = 60f, NearPlane = 0.1f, FarPlane = 1000f, AspectRatio = 1.777f };
            var data = converter.Serialize(component);

            Assert.AreEqual("60", data["Fov"]);
            Assert.AreEqual("0.1", data["NearPlane"]);
            Assert.AreEqual("1000", data["FarPlane"]);
            Assert.AreEqual("1.777", data["AspectRatio"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new Camera { Fov = 60f, NearPlane = 0.1f, FarPlane = 1000f, AspectRatio = 1.777f };
            var data = converter.Serialize(original);
            var deserialized = (Camera)converter.Deserialize(data);

            Assert.AreEqual(original.Fov, deserialized.Fov);
            Assert.AreEqual(original.NearPlane, deserialized.NearPlane);
            Assert.AreEqual(original.FarPlane, deserialized.FarPlane);
            Assert.AreEqual(original.AspectRatio, deserialized.AspectRatio);
        }
    }
}
