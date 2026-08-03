using Core.Render;
using Core.Resources.Data.Render;
using Engine.Resources.Provider;
using Engine_Test.Mocks;
using Math.Color;

namespace Engine_Test
{
    [TestClass]
    public sealed class MaterialProviderTests
    {
        private static readonly string basePath = "Assets/Materials";

        private static MaterialData CreateMaterialData() => new MaterialData
        {
            PixelShaderKey = "PBR",
            VertexShaderKey = "Linear",
            AlbedoTextureKey = "brick_albedo.png",
            NormalMapKey = "brick_normal.png",
            AlbedoColor = new ColorHDR(0.8f, 0.2f, 0.1f, 1.0f),
            Metallic = 0.0f,
            Roughness = 0.7f,
            RenderQueue = RenderQueue.Geometry
        };

        private static MockJsonLoader CreateTestLoader()
        {
            return new MockJsonLoader(CreateMaterialData());
        }

        private static MaterialProvider CreateTestProvider(MockJsonLoader loader)
        {
            return new MaterialProvider(loader, basePath);
        }

        [TestMethod]
        public void LoadResource_CallsLoaderWithCorrectPath()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("brick.json");

            var expected = Path.Combine(basePath, "brick.json");

            Assert.AreEqual(expected, loader.LastPath);
        }

        [TestMethod]
        public void LoadResource_ReturnsResourceWithKey()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            var material = provider.LoadResource("brick.json");

            Assert.AreEqual("brick.json", material.Key);
            Assert.AreEqual("PBR", material.Data.PixelShaderKey);
            Assert.AreEqual("Linear", material.Data.VertexShaderKey);
        }

        [TestMethod]
        public void LoadResource_SecondCall_ReturnsFromCache()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            var first = provider.LoadResource("brick.json");
            var second = provider.LoadResource("brick.json");

            Assert.AreSame(first, second);
            Assert.AreEqual(1, loader.LoadCount);
        }

        [TestMethod]
        public void HasResource_AfterLoad_ReturnsTrue()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("brick.json");

            Assert.IsTrue(provider.HasResource("brick.json"));
        }

        [TestMethod]
        public void HasResource_BeforeLoad_ReturnsFalse()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            Assert.IsFalse(provider.HasResource("brick.json"));
        }

        [TestMethod]
        public void UnloadResource_RemovesFromCache()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("brick.json");
            provider.UnloadResource("brick.json");

            Assert.IsFalse(provider.HasResource("brick.json"));
        }

        [TestMethod]
        public void UnloadResources_ClearsAllCache()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("brick.json");
            provider.LoadResource("wood.json");
            provider.UnloadResources();

            Assert.IsFalse(provider.HasResource("brick.json"));
            Assert.IsFalse(provider.HasResource("wood.json"));
        }
    }
}