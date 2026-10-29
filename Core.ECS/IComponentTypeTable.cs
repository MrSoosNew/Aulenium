namespace Core.ECS
{
    public interface IComponentTypeTable
    {
        int Count { get; }

        int GetOrRegister(Type type);
        int[] GetOrRegisterRange(IEnumerable<Type> types);
        bool TryGetId(Type type, out int id);
        Type? GetType(int id);
    }
}