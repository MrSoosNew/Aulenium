using Core.ECS.Components;
using Infrastructure.Converters;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class ShadowReceiverConverterTests
    {
        private readonly ShadowReceiverConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("ShadowReceiver", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_AnyData_ReturnsDefaultComponent()
        {
            var data = new Dictionary<string, string> { ["Junk"] = "data" };
            var component = (ShadowReceiver)converter.Deserialize(data);

            Assert.AreEqual(default, component);
        }

        [TestMethod]
        public void Serialize_ReturnsEmptyData()
        {
            var data = converter.Serialize(new ShadowReceiver());

            Assert.IsEmpty(data);
        }
    }
}