using Core.ECS;
using Core.ECS.Components;
using Infrastructure.Converters;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class HierarchyConverterTests
    {
        private readonly HierarchyConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("Hierarchy", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string>
            {
                ["Parent"] = "42",
                ["Level"] = "2"
            };
            var component = (Hierarchy)converter.Deserialize(data);

            Assert.AreEqual(new EntityId(42), component.Parent);
            Assert.AreEqual(2, component.Level);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var component = new Hierarchy(new EntityId(42), 2);
            var data = converter.Serialize(component);

            Assert.AreEqual("42", data["Parent"]);
            Assert.AreEqual("2", data["Level"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new Hierarchy(new EntityId(42), 2);
            var data = converter.Serialize(original);
            var deserialized = (Hierarchy)converter.Deserialize(data);

            Assert.AreEqual(original.Parent, deserialized.Parent);
            Assert.AreEqual(original.Level, deserialized.Level);
        }
    }
}