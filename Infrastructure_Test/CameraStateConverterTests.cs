using Core.ECS.Components;
using Infrastructure.Converters;
using Math.Matrix;
using Math.Vector;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class CameraStateConverterTests
    {
        private readonly CameraStateConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("CameraState", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["WorldPosition"] = "1 2 3",
                ["ViewMatrix"] = "1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1",
                ["ProjectionMatrix"] = "1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1",
                ["ViewProjectionMatrix"] = "1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1"
            };
            var component = (CameraState)converter.Deserialize(data);

            Assert.AreEqual(new Vector3(1, 2, 3), component.WorldPosition);
            Assert.AreEqual(Matrix4x4.Identity, component.ViewMatrix);
            Assert.AreEqual(Matrix4x4.Identity, component.ProjectionMatrix);
            Assert.AreEqual(Matrix4x4.Identity, component.ViewProjectionMatrix);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new CameraState
            {
                WorldPosition = new Vector3(1, 2, 3),
                ViewMatrix = Matrix4x4.Identity,
                ProjectionMatrix = Matrix4x4.Identity,
                ViewProjectionMatrix = Matrix4x4.Identity
            };
            var data = converter.Serialize(component);

            Assert.AreEqual("1 2 3", data["WorldPosition"]);
            Assert.AreEqual("1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1", data["ViewMatrix"]);
            Assert.AreEqual("1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1", data["ProjectionMatrix"]);
            Assert.AreEqual("1 0 0 0 0 1 0 0 0 0 1 0 0 0 0 1", data["ViewProjectionMatrix"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new CameraState
            {
                WorldPosition = new Vector3(1, 2, 3),
                ViewMatrix = Matrix4x4.Identity,
                ProjectionMatrix = Matrix4x4.Identity,
                ViewProjectionMatrix = Matrix4x4.Identity
            };
            var data = converter.Serialize(original);
            var deserialized = (CameraState)converter.Deserialize(data);

            Assert.AreEqual(original.WorldPosition, deserialized.WorldPosition);
            Assert.AreEqual(original.ViewMatrix, deserialized.ViewMatrix);
            Assert.AreEqual(original.ProjectionMatrix, deserialized.ProjectionMatrix);
            Assert.AreEqual(original.ViewProjectionMatrix, deserialized.ViewProjectionMatrix);
        }
    }
}