using Core.ECS.Components;

namespace Core.ECS.Types
{
    public class ComponentTypeRegistry
    {
        private readonly Dictionary<string, Type> nameToType = [];
        private readonly Dictionary<Type, string> typeToName = [];

        public void Register(Type type)
        {
            if (!typeof(IComponent).IsAssignableFrom(type))
                return;

            string name = type.Name;
            nameToType[name] = type;
            typeToName[type] = name;
        }

        public Type Resolve(string name)
        {
            if (nameToType.TryGetValue(name, out var type))
                return type;

            throw new InvalidOperationException($"Тип компонента '{name}' не зарегистрирован");
        }

        public string GetName(Type type)
        {
            if (typeToName.TryGetValue(type, out var name))
                return name;

            throw new InvalidOperationException($"Тип {type.Name} не зарегистрирован");
        }

        public IEnumerable<Type> GetAllTypes() => typeToName.Keys;
    }
}