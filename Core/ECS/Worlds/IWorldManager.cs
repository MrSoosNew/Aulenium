using Core.ECS.Entities;

namespace Core.ECS.Worlds
{
    public interface IWorldManager : IDisposable
    {
        public IWorld ActiveWorld { get; }
        public IReadOnlyCollection<IWorld> Worlds { get; }

        public IWorld CreateWorld(string name);
        public IWorld CreateWorld(string name, IEntityDatabase database);

        public bool SetActiveWorld(string name);
        public bool TryGetWorld(string name, out IWorld world);
        public bool HasWorld(string name);

        public bool DestroyWorld(string name);
        public void DestroyAllWorlds();

        public void Update(float deltaTime);
    }
}