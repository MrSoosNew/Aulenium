using Core.ECS.Contract;
using Engine.ECS;

namespace Engine_Test
{
    public struct TestComponent : IComponent
    {
        public int Value;
    }

    [TestClass]
    public sealed class ComponentPoolTests
    {
        [TestMethod]
        public void AssignComponent_NewEntity_AddsComponent()
        {
            var pool = new ComponentPool<TestComponent>();

            pool.AssignComponent(1, new TestComponent { Value = 42 });

            Assert.IsTrue(pool.HasComponent(1));
            Assert.AreEqual(42, pool.GetComponent(1).Value);
            Assert.AreEqual(1, pool.Count);
        }

        [TestMethod]
        public void AssignComponent_ExistingEntity_UpdatesComponent()
        {
            var pool = new ComponentPool<TestComponent>();

            pool.AssignComponent(1, new TestComponent { Value = 10 });
            pool.AssignComponent(1, new TestComponent { Value = 20 });

            Assert.AreEqual(20, pool.GetComponent(1).Value);
            Assert.AreEqual(1, pool.Count);
        }

        [TestMethod]
        public void GetComponent_NonExistentEntity_ThrowsException()
        {
            var pool = new ComponentPool<TestComponent>();

            try
            {
                pool.GetComponent(99);
                Assert.Fail("Ожидалось исключение KeyNotFoundException");
            }
            catch (KeyNotFoundException)
            {

            }
        }

        [TestMethod]
        public void HasComponent_ExistingEntity_ReturnsTrue()
        {
            var pool = new ComponentPool<TestComponent>();

            pool.AssignComponent(1, new TestComponent());

            Assert.IsTrue(pool.HasComponent(1));
        }

        [TestMethod]
        public void HasComponent_NonExistentEntity_ReturnsFalse()
        {
            var pool = new ComponentPool<TestComponent>();

            Assert.IsFalse(pool.HasComponent(99));
        }

        [TestMethod]
        public void RemoveComponent_ExistingEntity_RemovesComponent()
        {
            var pool = new ComponentPool<TestComponent>();

            pool.AssignComponent(1, new TestComponent());

            pool.RemoveComponent(1);

            Assert.IsFalse(pool.HasComponent(1));
            Assert.AreEqual(0, pool.Count);
        }

        [TestMethod]
        public void RemoveComponent_NonExistentEntity_DoesNothing()
        {
            var pool = new ComponentPool<TestComponent>();

            pool.RemoveComponent(99);

            Assert.AreEqual(0, pool.Count);
        }

        [TestMethod]
        public void Clear_RemovesAllComponents()
        {
            var pool = new ComponentPool<TestComponent>();

            pool.AssignComponent(1, new TestComponent());
            pool.AssignComponent(2, new TestComponent());
            pool.AssignComponent(3, new TestComponent());

            pool.ClearPool();

            Assert.AreEqual(0, pool.Count);
            Assert.IsFalse(pool.HasComponent(1));
            Assert.IsFalse(pool.HasComponent(2));
            Assert.IsFalse(pool.HasComponent(3));
        }

        [TestMethod]
        public void GetAllEntitiesWithComponent_ReturnsAllEntities()
        {
            var pool = new ComponentPool<TestComponent>();

            pool.AssignComponent(1, new TestComponent());
            pool.AssignComponent(5, new TestComponent());
            pool.AssignComponent(10, new TestComponent());

            var entities = pool.GetAllEntitiesWithComponent().ToList();

            Assert.HasCount(3, entities);
            Assert.Contains(1, entities);
            Assert.Contains(5, entities);
            Assert.Contains(10, entities);
        }

        [TestMethod]
        public void RemoveComponent_MultipleEntities_MaintainsCorrectIndices()
        {
            var pool = new ComponentPool<TestComponent>();

            pool.AssignComponent(1, new TestComponent { Value = 10 });
            pool.AssignComponent(2, new TestComponent { Value = 20 });
            pool.AssignComponent(3, new TestComponent { Value = 30 });

            pool.RemoveComponent(2);

            Assert.AreEqual(2, pool.Count);
            Assert.AreEqual(10, pool.GetComponent(1).Value);
            Assert.AreEqual(30, pool.GetComponent(3).Value);
        }
    }
}