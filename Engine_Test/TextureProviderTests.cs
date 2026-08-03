using Core.Resources.Data.Render;
using Engine.Resources.Provider;
using Engine_Test.Mocks;

namespace Engine_Test
{
    [TestClass]
    public sealed class TextureProviderTests
    {
        private static readonly string basePath = "Assets/Textures";

        private static TextureData CreateImageData() => new TextureData
        {
            Pixels = new byte[] { 255, 0, 0, 255 },
            Width = 1,
            Height = 1,
            Format = TextureFormat.Rgba32
        };

        private static MockImageLoader CreateTestLoader()
        {
            return new MockImageLoader(CreateImageData());
        }

        private static TextureProvider CreateTestProvider(MockImageLoader loader)
        {
            return new TextureProvider(loader, basePath);
        }

        [TestMethod]
        public void LoadResource_CallsLoaderWithCorrectPath()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("brick.png");

            var expected = Path.Combine(basePath, "brick.png");

            Assert.AreEqual(expected, loader.LastPath);
        }

        [TestMethod]
        public void LoadResource_ReturnsResourceWithKey()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            var texture = provider.LoadResource("brick.png");

            Assert.AreEqual("brick.png", texture.Key);
            Assert.AreEqual(1, texture.Data.Width);
            Assert.AreEqual(1, texture.Data.Height);
        }

        [TestMethod]
        public void LoadResource_SecondCall_ReturnsFromCache()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            var first = provider.LoadResource("brick.png");
            var second = provider.LoadResource("brick.png");

            Assert.AreSame(first, second);
            Assert.AreEqual(1, loader.LoadCount);
        }

        [TestMethod]
        public void HasResource_AfterLoad_ReturnsTrue()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("brick.png");

            Assert.IsTrue(provider.HasResource("brick.png"));
        }

        [TestMethod]
        public void HasResource_BeforeLoad_ReturnsFalse()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            Assert.IsFalse(provider.HasResource("brick.png"));
        }

        [TestMethod]
        public void UnloadResource_RemovesFromCache()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("brick.png");
            provider.UnloadResource("brick.png");

            Assert.IsFalse(provider.HasResource("brick.png"));
        }

        [TestMethod]
        public void UnloadResources_ClearsAllCache()
        {
            var loader = CreateTestLoader();
            var provider = CreateTestProvider(loader);

            provider.LoadResource("brick.png");
            provider.LoadResource("wood.png");
            provider.UnloadResources();

            Assert.IsFalse(provider.HasResource("brick.png"));
            Assert.IsFalse(provider.HasResource("wood.png"));
        }
    }
}