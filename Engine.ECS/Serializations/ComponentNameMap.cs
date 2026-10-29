using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using Core.ECS;

namespace Engine.ECS.Serializations
{
    public sealed class ComponentNameMap : IComponentNameMap
    {
        private readonly FrozenDictionary<string, Type> nameToType;
        private readonly FrozenDictionary<Type, string> typeToName;
        private readonly Type[] types;

        public ComponentNameMap() : this(ComponentNameScanner.Scan())
        {
        }

        public ComponentNameMap(IEnumerable<Type> componentTypes)
        {
            ArgumentNullException.ThrowIfNull(componentTypes);

            var byName = new Dictionary<string, Type>(StringComparer.Ordinal);

            foreach (var type in componentTypes)
            {
                if (!type.IsValueType)
                    continue;

                if (!typeof(IComponent).IsAssignableFrom(type))
                    continue;

                if (typeof(IRuntimeComponent).IsAssignableFrom(type))
                    continue;

                var name = type.FullName;

                if (name is null)
                    continue;

                byName[name] = type;
            }

            var uniqueTypes = byName.Values.ToArray();

            nameToType = byName.ToFrozenDictionary(StringComparer.Ordinal);
            typeToName = uniqueTypes.ToFrozenDictionary(t => t, t => t.FullName!);
            types = uniqueTypes;
        }

        public IEnumerable<Type> GetTypes() => types;

        public bool TryResolve(string name, [NotNullWhen(true)] out Type? type)
        {
            ArgumentNullException.ThrowIfNull(name);

            if (nameToType.TryGetValue(name, out var found))
            {
                type = found;
                return true;
            }

            type = null;
            return false;
        }

        public Type Resolve(string name)
        {
            if (TryResolve(name, out var type))
                return type;

            throw new InvalidOperationException($"Компонент '{name}' не зарегистрирован");
        }

        public bool TryGetName(Type type, [NotNullWhen(true)] out string? name)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (typeToName.TryGetValue(type, out var found))
            {
                name = found;
                return true;
            }

            name = null;
            return false;
        }

        public string GetName(Type type)
        {
            if (TryGetName(type, out var name))
                return name;

            throw new InvalidOperationException($"Компонент {type.FullName ?? type.Name} не зарегистрирован");
        }
    }
}