namespace Core.ECS.Components
{
    public readonly struct EntityId : IEquatable<EntityId>
    {
        public readonly int Value;

        public EntityId(int value)
        {
            Value = value;
        }

        public bool IsNone => Value < 0;
        public static EntityId None => new(-1);
        public EntityId Remap(Dictionary<EntityId, EntityId> mapping)
        {
            if (IsNone) return this;
            return mapping.TryGetValue(this, out var newId) ? newId : this;
        }

        public static bool operator ==(EntityId a, EntityId b) => a.Value == b.Value;
        public static bool operator !=(EntityId a, EntityId b) => !(a == b);

        public bool Equals(EntityId other) => Value == other.Value;
        public override bool Equals(object obj) => obj is EntityId other && Equals(other);
        public override int GetHashCode() => Value;
        public override string ToString() => IsNone ? "None" : Value.ToString();
    }
}