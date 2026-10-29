using Core.ECS;

namespace Engine.ECS.Types;

public sealed class ComponentTypeTable : IComponentTypeTable
{
    private readonly object gate = new();
    private readonly Dictionary<Type, int> typeToId = [];
    private readonly List<Type> idToType = [];

    public ComponentTypeTable() : this(null)
    {
    }

    public ComponentTypeTable(IEnumerable<Type> types)
    {
        if (types == null)
            return;

        GetOrRegisterRange(types);
    }

    public int Count
    {
        get
        {
            lock (gate)
                return idToType.Count;
        }
    }

    public int GetOrRegister(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        lock (gate)
        {
            if (typeToId.TryGetValue(type, out int id))
                return id;

            id = idToType.Count;

            typeToId.Add(type, id);
            idToType.Add(type);

            return id;
        }
    }

    public int[] GetOrRegisterRange(IEnumerable<Type> types)
    {
        ArgumentNullException.ThrowIfNull(types);

        var typeList = types as IList<Type> ?? types.ToList();
        var result = new int[typeList.Count];

        lock (gate)
        {
            for (int i = 0; i < typeList.Count; i++)
            {
                var type = typeList[i];
                ArgumentNullException.ThrowIfNull(type);

                if (typeToId.TryGetValue(type, out int id))
                {
                    result[i] = id;
                    continue;
                }

                id = idToType.Count;

                typeToId.Add(type, id);
                idToType.Add(type);

                result[i] = id;
            }
        }

        return result;
    }

    public bool TryGetId(Type type, out int id)
    {
        lock (gate)
            return typeToId.TryGetValue(type, out id);
    }

    public Type? GetType(int id)
    {
        lock (gate)
            return (uint)id < (uint)idToType.Count ? idToType[id] : null;
    }
}