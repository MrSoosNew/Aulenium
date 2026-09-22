using Core.ECS.Components;
using Core.ECS.Entities;
using Core.ECS.Pools;
using Core.ECS.Queries;
using Core.ECS.Types;
using Core.Math.Utilities;

namespace Engine.ECS.Entities
{
    public class EntityDatabase : IEntityDatabase
    {
        private const int InitialPoolsCapacity = 32;

        private int nextEntityId = 0;
        private readonly Stack<int> freeEntityIds = new();
        private readonly HashSet<int> activeEntityIds = [];

        private IComponentPool[] poolStorage = new IComponentPool[InitialPoolsCapacity];

        public EntityId CreateEntity()
        {
            int id = ObtainNextEntityId();
            activeEntityIds.Add(id);

            return new EntityId(id);
        }

        public IEntityBuilder CreateEntityWithBuilder()
        {
            var id = CreateEntity();

            return new EntityBuilder(id, this);
        }

        public void DestroyEntity(EntityId entityId)
        {
            EnsureValidEntity(entityId);

            int id = entityId.Value;
            RemoveEntityFromStorage(id);

            activeEntityIds.Remove(id);
            freeEntityIds.Push(id);
        }

        public bool IsEntityExists(EntityId entityId)
        {
            return IsValidAndActive(entityId);
        }

        public void AddComponent<T>(EntityId entityId, T component) where T : struct, IComponent
        {
            EnsureValidEntity(entityId);
            GetPool<T>().AssignComponent(entityId.Value, component);
        }

        public void RemoveComponent<T>(EntityId entityId) where T : struct, IComponent
        {
            EnsureValidEntity(entityId);
            GetPool<T>().RemoveComponent(entityId.Value);
        }

        public bool HasComponent<T>(EntityId entityId) where T : struct, IComponent
        {
            EnsureValidEntity(entityId);

            return GetPool<T>().HasComponent(entityId.Value);
        }

        public ref T GetComponent<T>(EntityId entityId) where T : struct, IComponent
        {
            EnsureValidEntity(entityId);

            return ref GetPool<T>().GetComponent(entityId.Value);
        }

        public IEnumerable<EntityId> GetAllEntities()
        {
            foreach (int id in activeEntityIds)
                yield return new EntityId(id);
        }

        public Query1Enumerable<T> Query<T>()
            where T : struct, IComponent
        {
            return new Query1Enumerable<T>(GetPool<T>());
        }

        public Query2Enumerable<T1, T2> Query<T1, T2>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
        {
            return new Query2Enumerable<T1, T2>(
                GetPool<T1>(), 
                GetPool<T2>());
        }

        public Query3Enumerable<T1, T2, T3> Query<T1, T2, T3>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
        {
            return new Query3Enumerable<T1, T2, T3>(
                GetPool<T1>(), 
                GetPool<T2>(), 
                GetPool<T3>());
        }

        public Query4Enumerable<T1, T2, T3, T4> Query<T1, T2, T3, T4>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent
        {
            return new Query4Enumerable<T1, T2, T3, T4>(
                GetPool<T1>(), 
                GetPool<T2>(), 
                GetPool<T3>(), 
                GetPool<T4>());
        }

        public Query5Enumerable<T1, T2, T3, T4, T5> Query<T1, T2, T3, T4, T5>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent
            where T5 : struct, IComponent
        {
            return new Query5Enumerable<T1, T2, T3, T4, T5>(
                GetPool<T1>(), 
                GetPool<T2>(), 
                GetPool<T3>(), 
                GetPool<T4>(), 
                GetPool<T5>());
        }

        public Query6Enumerable<T1, T2, T3, T4, T5, T6> Query<T1, T2, T3, T4, T5, T6>()
            where T1 : struct, IComponent
            where T2 : struct, IComponent
            where T3 : struct, IComponent
            where T4 : struct, IComponent
            where T5 : struct, IComponent
            where T6 : struct, IComponent
        {
            return new Query6Enumerable<T1, T2, T3, T4, T5, T6>(
                GetPool<T1>(),
                GetPool<T2>(),
                GetPool<T3>(),
                GetPool<T4>(),
                GetPool<T5>(),
                GetPool<T6>());
        }

        public void Dispose()
        {
            ClearStorage();
            activeEntityIds.Clear();
            freeEntityIds.Clear();
            nextEntityId = 0;
        }

        private bool IsValidAndActive(EntityId entityId)
        {
            return !entityId.IsNone && activeEntityIds.Contains(entityId.Value);
        }

        private void EnsureValidEntity(EntityId entityId)
        {
            if (!IsValidAndActive(entityId))
                throw new ArgumentException($"Сущность {entityId} не существует или неактивна.", nameof(entityId));
        }

        private int ObtainNextEntityId()
        {
            return freeEntityIds.Count > 0 ? freeEntityIds.Pop() : nextEntityId++;
        }

        private void RemoveEntityFromStorage(int entityId)
        {
            for (int i = 0; i < poolStorage.Length; i++)
                poolStorage[i]?.RemoveComponent(entityId);
        }

        private void ClearStorage()
        {
            for (int i = 0; i < poolStorage.Length; i++)
                poolStorage[i]?.ClearPool();
        }

        private ComponentPool<T> GetPool<T>() where T : struct, IComponent
        {
            int typeId = ComponentType<T>.Id;

            EnsurePoolStorageCapacity(typeId);

            var pool = (ComponentPool<T>)poolStorage[typeId];
            if (pool == null)
            {
                pool = new ComponentPool<T>();
                poolStorage[typeId] = pool;
            }

            return pool;
        }

        private void EnsurePoolStorageCapacity(int requiredTypeId)
        {
            if (requiredTypeId >= poolStorage.Length)
            {
                int newCapacity = MathUtils.Max(requiredTypeId + 1, poolStorage.Length * 2);
                Array.Resize(ref poolStorage, newCapacity);
            }
        }
    }
}