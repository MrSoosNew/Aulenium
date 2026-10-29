using System.Diagnostics.CodeAnalysis;

namespace Core.ECS
{
    public interface IComponentNameMap
    {
        IEnumerable<Type> GetTypes();
        bool TryResolve(string name, [NotNullWhen(true)] out Type? type);
        Type Resolve(string name);
        bool TryGetName(Type type, [NotNullWhen(true)] out string? name);
        string GetName(Type type);
    }
}