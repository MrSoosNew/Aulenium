namespace App.WorldEditor.Editor
{
    public class EntityClipboard
    {
        private readonly List<Dictionary<Type, object>> entities = [];

        public bool IsEmpty => entities.Count == 0;
        public int Count => entities.Count;

        public void Clear() => entities.Clear();

        public void Set(IEnumerable<Dictionary<Type, object>> entitiesToCopy)
        {
            entities.Clear();
            entities.AddRange(entitiesToCopy);
        }

        public IReadOnlyCollection<Dictionary<Type, object>> GetEntities() => entities;
    }
}