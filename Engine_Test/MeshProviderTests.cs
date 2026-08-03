using Core.Resources.Data.Geometries;
using Engine.Resources.Provider;
using Engine_Test.Mocks;
using Math.Bound;
using Math.Vector;

namespace Engine_Test
{
    [TestClass]
    public sealed class MeshProviderTests
    {
        private static readonly string basePath = "Assets/Models";

        private static MeshData CreateMeshData() => new MeshData
        {
            Vertices = new Vertex[]
            {
                new Vertex(Vector3.Zero, Vector3.UnitY, Vector2.Zero, new Math.Color.Color32(255, 255, 255, 255))
            },
            Indices = new int[] { 0 },
            Bounds = new Bounds(Vector3.Zero, Vector3.One)
        };

        private static MockModelLoader CreateTestLoader()
        {
            return new MockModelLoader(CreateMeshData());
        }

        private static MeshProvider CreateTestProvider(MockModelLoader loader)
        {
            return new MeshProvider(loader, basePath);
        }

        [TestMethod]
        public void LoadResource_CallsLoaderWithCorrectPath()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("cube.obj");

            var expected = Path.Combine(basePath, "cube.obj");

            Assert.AreEqual(expected, loader.LastPath);
        }

        [TestMethod]
        public void LoadResource_ReturnsResourceWithKey()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            var mesh = provider.LoadResource("cube.obj");

            Assert.AreEqual("cube.obj", mesh.Key);
            Assert.HasCount(1, mesh.Data.Vertices);
        }

        [TestMethod]
        public void LoadResource_SecondCall_ReturnsFromCache()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            var first = provider.LoadResource("cube.obj");
            var second = provider.LoadResource("cube.obj");

            Assert.AreSame(first, second);
            Assert.AreEqual(1, loader.LoadCount);
        }

        [TestMethod]
        public void HasResource_AfterLoad_ReturnsTrue()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("cube.obj");

            Assert.IsTrue(provider.HasResource("cube.obj"));
        }

        [TestMethod]
        public void HasResource_BeforeLoad_ReturnsFalse()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            Assert.IsFalse(provider.HasResource("cube.obj"));
        }

        [TestMethod]
        public void UnloadResource_RemovesFromCache()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("cube.obj");
            provider.UnloadResource("cube.obj");

            Assert.IsFalse(provider.HasResource("cube.obj"));
        }

        [TestMethod]
        public void UnloadResources_ClearsAllCache()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("cube.obj");
            provider.LoadResource("sphere.obj");
            provider.UnloadResources();

            Assert.IsFalse(provider.HasResource("cube.obj"));
            Assert.IsFalse(provider.HasResource("sphere.obj"));
        }
    }
}