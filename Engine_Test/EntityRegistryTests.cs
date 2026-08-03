using Core.ECS;
using Core.ECS.Contract;
using Engine.ECS;

namespace Engine_Test
{
    public struct PositionComponent : IComponent
    {
        public float X, Y, Z;
    }

    public struct VelocityComponent : IComponent
    {
        public float X, Y, Z;
    }

    public struct HealthComponent : IComponent
    {
        public int Value;
    }

    [TestClass]
    public sealed class EntityRegistryTests
    {
        [TestMethod]
        public void CreateEntity_ReturnsValidEntityId()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();

            Assert.IsFalse(entity.IsNone);
            Assert.IsTrue(registry.IsEntityExists(entity));
            Assert.AreEqual(1, registry.ActiveEntitiesCount);
        }

        [TestMethod]
        public void CreateEntity_MultipleEntities_ReturnsUniqueIds()
        {
            var registry = new EntityDatabase();
            var entity1 = registry.CreateEntity();
            var entity2 = registry.CreateEntity();
            var entity3 = registry.CreateEntity();

            Assert.AreNotEqual(entity1, entity2);
            Assert.AreNotEqual(entity2, entity3);
            Assert.AreEqual(3, registry.ActiveEntitiesCount);
        }

        [TestMethod]
        public void DestroyEntity_ExistingEntity_RemovesEntity()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();

            registry.DestroyEntity(entity);

            Assert.IsFalse(registry.IsEntityExists(entity));
            Assert.AreEqual(0, registry.ActiveEntitiesCount);
        }

        [TestMethod]
        public void DestroyEntity_NonExistentEntity_ThrowsException()
        {
            var registry = new EntityDatabase();

            try
            {
                registry.DestroyEntity(new EntityId(99));
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {

            }
        }

        [TestMethod]
        public void DestroyEntity_NoneEntity_ThrowsException()
        {
            var registry = new EntityDatabase();

            try
            {
                registry.DestroyEntity(EntityId.None);
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {

            }
        }

        [TestMethod]
        public void DestroyEntity_WithComponents_RemovesAllComponents()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();
            registry.AddComponent(entity, new PositionComponent { X = 1 });
            registry.AddComponent(entity, new VelocityComponent { X = 2 });

            registry.DestroyEntity(entity);

            Assert.IsFalse(registry.IsEntityExists(entity));
            Assert.AreEqual(0, registry.GetComponentCount<PositionComponent>());
            Assert.AreEqual(0, registry.GetComponentCount<VelocityComponent>());
        }

        [TestMethod]
        public void Exists_ValidEntity_ReturnsTrue()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();

            Assert.IsTrue(registry.IsEntityExists(entity));
        }

        [TestMethod]
        public void Exists_NoneEntity_ReturnsFalse()
        {
            var registry = new EntityDatabase();

            Assert.IsFalse(registry.IsEntityExists(EntityId.None));
        }

        [TestMethod]
        public void Exists_NonExistentEntity_ReturnsFalse()
        {
            var registry = new EntityDatabase();

            Assert.IsFalse(registry.IsEntityExists(new EntityId(99)));
        }

        [TestMethod]
        public void AddComponent_ValidEntity_AddsComponent()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();

            registry.AddComponent(entity, new PositionComponent { X = 10, Y = 20, Z = 30 });

            Assert.IsTrue(registry.HasComponent<PositionComponent>(entity));
            var pos = registry.GetComponent<PositionComponent>(entity);
            Assert.AreEqual(10, pos.X);
            Assert.AreEqual(20, pos.Y);
            Assert.AreEqual(30, pos.Z);
        }

        [TestMethod]
        public void AddComponent_NoneEntity_ThrowsException()
        {
            var registry = new EntityDatabase();

            try
            {
                registry.AddComponent(EntityId.None, new PositionComponent());
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {

            }
        }

        [TestMethod]
        public void AddComponent_NonExistentEntity_ThrowsException()
        {
            var registry = new EntityDatabase();

            try
            {
                registry.AddComponent(new EntityId(99), new PositionComponent());
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {

            }
        }

        [TestMethod]
        public void AddComponent_ExistingComponent_UpdatesComponent()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();

            registry.AddComponent(entity, new PositionComponent { X = 10 });
            registry.AddComponent(entity, new PositionComponent { X = 20 });

            var pos = registry.GetComponent<PositionComponent>(entity);
            Assert.AreEqual(20, pos.X);
        }

        [TestMethod]
        public void RemoveComponent_ExistingComponent_RemovesComponent()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();
            registry.AddComponent(entity, new PositionComponent());

            registry.RemoveComponent<PositionComponent>(entity);

            Assert.IsFalse(registry.HasComponent<PositionComponent>(entity));
        }

        [TestMethod]
        public void RemoveComponent_NonExistentEntity_ThrowsException()
        {
            var registry = new EntityDatabase();

            try
            {
                registry.RemoveComponent<PositionComponent>(new EntityId(99));
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {

            }
        }

        [TestMethod]
        public void HasComponent_ExistingComponent_ReturnsTrue()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();
            registry.AddComponent(entity, new PositionComponent());

            Assert.IsTrue(registry.HasComponent<PositionComponent>(entity));
        }

        [TestMethod]
        public void HasComponent_NonExistentComponent_ReturnsFalse()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();

            Assert.IsFalse(registry.HasComponent<PositionComponent>(entity));
        }

        [TestMethod]
        public void HasComponent_NoneEntity_ThrowsException()
        {
            var registry = new EntityDatabase();

            try
            {
                registry.HasComponent<PositionComponent>(EntityId.None);
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {

            }
        }

        [TestMethod]
        public void GetComponent_ReturnsCorrectComponent()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();
            registry.AddComponent(entity, new HealthComponent { Value = 100 });

            var health = registry.GetComponent<HealthComponent>(entity);

            Assert.AreEqual(100, health.Value);
        }

        [TestMethod]
        public void GetComponent_NonExistentEntity_ThrowsException()
        {
            var registry = new EntityDatabase();

            try
            {
                registry.GetComponent<PositionComponent>(new EntityId(99));
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {

            }
        }

        [TestMethod]
        public void GetComponent_NoneEntity_ThrowsException()
        {
            var registry = new EntityDatabase();

            try
            {
                registry.GetComponent<PositionComponent>(EntityId.None);
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {

            }
        }

        [TestMethod]
        public void GetComponentCount_ReturnsCorrectCount()
        {
            var registry = new EntityDatabase();
            var entity1 = registry.CreateEntity();
            var entity2 = registry.CreateEntity();
            var entity3 = registry.CreateEntity();

            registry.AddComponent(entity1, new PositionComponent());
            registry.AddComponent(entity3, new PositionComponent());

            Assert.AreEqual(2, registry.GetComponentCount<PositionComponent>());
        }

        [TestMethod]
        public void GetComponentCount_NoComponents_ReturnsZero()
        {
            var registry = new EntityDatabase();

            Assert.AreEqual(0, registry.GetComponentCount<PositionComponent>());
        }

        [TestMethod]
        public void GetAllEntities_ReturnsAllActiveEntities()
        {
            var registry = new EntityDatabase();
            var entity1 = registry.CreateEntity();
            var entity2 = registry.CreateEntity();
            var entity3 = registry.CreateEntity();

            registry.DestroyEntity(entity2);

            var entities = registry.GetAllEntities().ToList();

            Assert.HasCount(2, entities);
            Assert.Contains(entity1, entities);
            Assert.Contains(entity3, entities);
            Assert.DoesNotContain(entity2, entities);
        }

        [TestMethod]
        public void GetAllEntities_EmptyRegistry_ReturnsEmpty()
        {
            var registry = new EntityDatabase();

            var entities = registry.GetAllEntities().ToList();

            Assert.IsEmpty(entities);
        }

        [TestMethod]
        public void Query_SingleComponent_ReturnsMatchingEntities()
        {
            var registry = new EntityDatabase();
            var entity1 = registry.CreateEntity();
            var entity2 = registry.CreateEntity();
            var entity3 = registry.CreateEntity();

            registry.AddComponent(entity1, new PositionComponent { X = 1 });
            registry.AddComponent(entity3, new PositionComponent { X = 3 });

            var results = registry.Query<PositionComponent>().ToList();

            Assert.HasCount(2, results);
            Assert.IsTrue(results.Any(r => r.Id == entity1));
            Assert.IsTrue(results.Any(r => r.Id == entity3));
        }

        [TestMethod]
        public void Query_SingleComponent_NoMatches_ReturnsEmpty()
        {
            var registry = new EntityDatabase();
            registry.CreateEntity();
            registry.CreateEntity();

            var results = registry.Query<PositionComponent>().ToList();

            Assert.IsEmpty(results);
        }

        [TestMethod]
        public void Query_TwoComponents_ReturnsOnlyMatchingEntities()
        {
            var registry = new EntityDatabase();
            var entity1 = registry.CreateEntity();
            var entity2 = registry.CreateEntity();
            var entity3 = registry.CreateEntity();

            registry.AddComponent(entity1, new PositionComponent());
            registry.AddComponent(entity1, new VelocityComponent());

            registry.AddComponent(entity2, new PositionComponent());

            registry.AddComponent(entity3, new PositionComponent());
            registry.AddComponent(entity3, new VelocityComponent());

            var results = registry.Query<PositionComponent, VelocityComponent>().ToList();

            Assert.HasCount(2, results);
            Assert.IsTrue(results.Any(r => r.Id == entity1));
            Assert.IsTrue(results.Any(r => r.Id == entity3));
        }

        [TestMethod]
        public void Query_TwoComponents_NoMatches_ReturnsEmpty()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();
            registry.AddComponent(entity, new PositionComponent());

            var results = registry.Query<PositionComponent, VelocityComponent>().ToList();

            Assert.IsEmpty(results);
        }

        [TestMethod]
        public void Query_ThreeComponents_ReturnsOnlyMatchingEntities()
        {
            var registry = new EntityDatabase();
            var entity1 = registry.CreateEntity();
            var entity2 = registry.CreateEntity();

            registry.AddComponent(entity1, new PositionComponent());
            registry.AddComponent(entity1, new VelocityComponent());
            registry.AddComponent(entity1, new HealthComponent { Value = 100 });

            registry.AddComponent(entity2, new PositionComponent());
            registry.AddComponent(entity2, new VelocityComponent());

            var results = registry.Query<PositionComponent, VelocityComponent, HealthComponent>().ToList();

            Assert.HasCount(1, results);
            Assert.AreEqual(entity1, results[0].Id);
            Assert.AreEqual(100, results[0].C3.Value);
        }

        [TestMethod]
        public void Query_ThreeComponents_NoMatches_ReturnsEmpty()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntity();
            registry.AddComponent(entity, new PositionComponent());
            registry.AddComponent(entity, new VelocityComponent());

            var results = registry.Query<PositionComponent, VelocityComponent, HealthComponent>().ToList();

            Assert.IsEmpty(results);
        }

        [TestMethod]
        public void Clear_RemovesAllEntitiesAndComponents()
        {
            var registry = new EntityDatabase();
            var entity1 = registry.CreateEntity();
            var entity2 = registry.CreateEntity();

            registry.AddComponent(entity1, new PositionComponent());
            registry.AddComponent(entity2, new PositionComponent());

            registry.Dispose();

            Assert.AreEqual(0, registry.ActiveEntitiesCount);
            Assert.AreEqual(0, registry.GetComponentCount<PositionComponent>());
            Assert.IsFalse(registry.IsEntityExists(entity1));
            Assert.IsFalse(registry.IsEntityExists(entity2));
        }

        [TestMethod]
        public void Create_EntityBuilder_CreatesEntityWithComponents()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntityWithBuilder()
                .With(new PositionComponent { X = 5 })
                .With(new VelocityComponent { X = 10 })
                .Build();

            Assert.IsTrue(registry.IsEntityExists(entity));
            Assert.IsTrue(registry.HasComponent<PositionComponent>(entity));
            Assert.IsTrue(registry.HasComponent<VelocityComponent>(entity));
            Assert.AreEqual(5, registry.GetComponent<PositionComponent>(entity).X);
            Assert.AreEqual(10, registry.GetComponent<VelocityComponent>(entity).X);
        }

        [TestMethod]
        public void Create_EntityBuilder_EmptyBuilder_CreatesEntityWithoutComponents()
        {
            var registry = new EntityDatabase();
            var entity = registry.CreateEntityWithBuilder().Build();

            Assert.IsTrue(registry.IsEntityExists(entity));
            Assert.AreEqual(1, registry.ActiveEntitiesCount);
        }

        [TestMethod]
        public void DestroyEntity_ReusesEntityId()
        {
            var registry = new EntityDatabase();
            var entity1 = registry.CreateEntity();
            registry.DestroyEntity(entity1);

            var entity2 = registry.CreateEntity();

            Assert.AreEqual(entity1, entity2);
        }

        [TestMethod]
        public void DestroyEntity_MultipleEntities_ReusesIdsInCorrectOrder()
        {
            var registry = new EntityDatabase();
            var entity1 = registry.CreateEntity();
            var entity2 = registry.CreateEntity();

            registry.DestroyEntity(entity2);
            registry.DestroyEntity(entity1);

            var entity3 = registry.CreateEntity();
            var entity4 = registry.CreateEntity();

            Assert.AreEqual(entity1, entity3);
            Assert.AreEqual(entity2, entity4);
        }

        [TestMethod]
        public void ActiveEntitiesCount_ReflectsCurrentState()
        {
            var registry = new EntityDatabase();
            Assert.AreEqual(0, registry.ActiveEntitiesCount);

            var entity1 = registry.CreateEntity();
            Assert.AreEqual(1, registry.ActiveEntitiesCount);

            var entity2 = registry.CreateEntity();
            Assert.AreEqual(2, registry.ActiveEntitiesCount);

            registry.DestroyEntity(entity1);
            Assert.AreEqual(1, registry.ActiveEntitiesCount);

            registry.Dispose();
            Assert.AreEqual(0, registry.ActiveEntitiesCount);
        }
    }
}