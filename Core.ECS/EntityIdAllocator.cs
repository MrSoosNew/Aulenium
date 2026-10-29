namespace Core.ECS;

public sealed class EntityIdAllocator
{
    private readonly object gate = new();
    private int nextId;
    private readonly Stack<int> freeIds = new();
    private readonly HashSet<int> activeIds = [];

    public EntityId Create()
    {
        lock (gate)
        {
            int id = freeIds.Count > 0
                ? freeIds.Pop()
                : nextId++;

            activeIds.Add(id);
            return new EntityId(id);
        }
    }

    public void Destroy(EntityId entityId)
    {
        lock (gate)
        {
            EnsureExistsCore(entityId);
            activeIds.Remove(entityId.Value);
            freeIds.Push(entityId.Value);
        }
    }

    public void EnsureExists(EntityId entityId)
    {
        lock (gate)
        {
            EnsureExistsCore(entityId);
        }
    }

    public bool Exists(EntityId entityId)
    {
        lock (gate)
        {
            return !entityId.IsNone && activeIds.Contains(entityId.Value);
        }
    }

    public IEnumerable<EntityId> GetAll()
    {
        lock (gate)
        {
            var snapshot = activeIds.ToArray();
            return snapshot.Select(id => new EntityId(id));
        }
    }

    public void Clear()
    {
        lock (gate)
        {
            activeIds.Clear();
            freeIds.Clear();
            nextId = 0;
        }
    }

    private void EnsureExistsCore(EntityId entityId)
    {
        if (!entityId.IsNone && !activeIds.Contains(entityId.Value))
            throw new ArgumentException($"Сущность {entityId} не существует", nameof(entityId));
    }
}