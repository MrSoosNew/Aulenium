using Core.ECS.Entities;

namespace Core.Resources.Data.Environments
{
    public interface IWorldManager : IDisposable
    {
        public World ActiveWorld { get; }
        public IReadOnlyCollection<World> Worlds { get; }

        public World CreateWorld(string key, string name = null);
        public World CreateWorld(string key, string name, IEntityDatabase database);

        public World LoadWorld(string key);
        public bool SaveWorld(string key, World world);

        public bool SetActiveWorld(string name);
        public bool TryGetWorld(string name, out World world);
        public bool HasWorld(string name);

        public bool DestroyWorld(string name);

        public void Update(float deltaTime);
        public void Clear();
    }
}