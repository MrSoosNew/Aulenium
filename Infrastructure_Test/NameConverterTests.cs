using Core.ECS.Components;
using Infrastructure.Converters;

namespace Infrastructure_Test
{
    [TestClass]
    public sealed class NameConverterTests
    {
        private readonly NameConverter converter = new();

        [TestMethod]
        public void ComponentName_ReturnsCorrectName()
        {
            Assert.AreEqual("Name", converter.ComponentName);
        }

        [TestMethod]
        public void Deserialize_ValidData_ReturnsCorrectComponent()
        {
            var data = new Dictionary<string, string> { ["EntityName"] = "Player" };
            var component = (Name)converter.Deserialize(data);

            Assert.AreEqual("Player", component.EntityName);
        }

        [TestMethod]
        public void Serialize_ValidComponent_ReturnsCorrectData()
        {
            var data = converter.Serialize(new Name("Enemy"));

            Assert.AreEqual("Enemy", data["EntityName"]);
        }

        [TestMethod]
        public void RoundTrip_SerializeThenDeserialize_ReturnsSameValue()
        {
            var original = new Name("TestEntity");
            var data = converter.Serialize(original);
            var deserialized = (Name)converter.Deserialize(data);

            Assert.AreEqual(original.EntityName, deserialized.EntityName);
        }
    }
}