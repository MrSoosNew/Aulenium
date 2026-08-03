using Core.ECS.Contract;

namespace Engine_Test.Mocks
{
    public class MockEntityDatabaseSerializer : IEntityDatabaseSerializer
    {
        public int DeserializeCount { get; private set; }
        public string LastTypeName { get; private set; }

        private readonly Dictionary<string, object> componentsToReturn = new();
        private readonly Dictionary<string, Type> componentMap = new();

        public void SetupDeserialize(string typeName, object component, Type componentType)
        {
            componentsToReturn[typeName] = component;
            componentMap[typeName] = componentType;
        }

        public void Register(IComponentConverter converter) { }

        public object Deserialize(string typeName, IDictionary<string, string> data)
        {
            DeserializeCount++;
            LastTypeName = typeName;
            return componentsToReturn[typeName];
        }

        public IDictionary<string, string> Serialize(object component) => new Dictionary<string, string>();

        public Type GetComponentType(string typeName) => componentMap[typeName];
    }
}