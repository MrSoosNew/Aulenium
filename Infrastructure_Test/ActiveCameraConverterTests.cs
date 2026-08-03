using Core.ECS.Components;

using static Infrastructure.Converters.CameraStateConverter;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class ActiveCameraConverterTests
    {
        private readonly ActiveCameraConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("ActiveCamera", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_AnyData_ReturnsDefaultComponent()
        {
            var data = new Dictionary<string, string> { ["Junk"] = "data" };
            var component = (ActiveCamera)converter.Deserialize(data);

            Assert.AreEqual(default, component);
        }

        [TestMethod]
        public void Serialize_ReturnsEmptyData()
        {
            var data = converter.Serialize(new ActiveCamera());
            Assert.IsEmpty(data);
        }
    }
}