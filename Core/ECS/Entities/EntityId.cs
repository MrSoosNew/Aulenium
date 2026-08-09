namespace Core.ECS.Entities
{
    public readonly record struct EntityId
    {
        public readonly int Value;

        public EntityId(int value)
        {
            Value = value;
        }

        public bool IsNone => Value < 0;

        public static EntityId None => new(-1);

        public override string ToString() => IsNone ? "None" : Value.ToString();
    }
}