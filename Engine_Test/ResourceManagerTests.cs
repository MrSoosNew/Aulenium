using Core.Resources.Data.Geometries;
using Core.Resources.Data.Render;
using Engine.Resources;
using Engine_Test.Mocks;

namespace Engine_Test
{
    [TestClass]
    public sealed class ResourceManagerTests
    {
        private static Texture CreateTestTexture() => new Texture
        {
            Key = "test.png",
            Data = new TextureData
            {
                Pixels = new byte[] { 255, 0, 0, 255 },
                Width = 1,
                Height = 1,
                Format = TextureFormat.Rgba32
            }
        };

        private static MockResourceProvider<Texture> CreateTestProvider()
        {
            return new MockResourceProvider<Texture>(CreateTestTexture());
        }

        private static ResourceService CreateTestManager()
        {
            return new ResourceService();
        }

        [TestMethod]
        public void RegisterProvider_ValidProvider_Succeeds()
        {
            var manager = CreateTestManager();
            var provider = CreateTestProvider();

            manager.RegisterProvider(provider);

            // Если исключение не брошено — тест пройден
        }

        [TestMethod]
        public void RegisterProvider_NullProvider_ThrowsException()
        {
            var manager = CreateTestManager();

            try
            {
                manager.RegisterProvider<Texture>(null);

                Assert.Fail("Ожидалось исключение ArgumentNullException");
            }
            catch (ArgumentNullException)
            {

            }
        }

        [TestMethod]
        public void GetResource_RegisteredProvider_DelegatesToProvider()
        {
            var manager = CreateTestManager();
            var provider = CreateTestProvider();
            manager.RegisterProvider(provider);

            var texture = manager.GetResource<Texture>("test.png");

            Assert.AreEqual("test.png", provider.LastLoadedKey);
            Assert.AreEqual(1, provider.LoadCount);
        }

        [TestMethod]
        public void GetResource_UnregisteredProvider_ThrowsException()
        {
            var manager = CreateTestManager();

            try
            {
                manager.GetResource<Texture>("test.png");

                Assert.Fail("Ожидалось исключение InvalidOperationException");
            }
            catch (InvalidOperationException)
            {

            }
        }

        [TestMethod]
        public void GetResource_EmptyKey_ThrowsException()
        {
            var manager = CreateTestManager();
            var provider = CreateTestProvider();
            manager.RegisterProvider(provider);

            try
            {
                manager.GetResource<Texture>("");

                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {

            }
        }

        [TestMethod]
        public void GetResource_NullKey_ThrowsException()
        {
            var manager = CreateTestManager();
            var provider = CreateTestProvider();
            manager.RegisterProvider(provider);

            try
            {
                manager.GetResource<Texture>(null);

                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException)
            {

            }
        }

        [TestMethod]
        public void HasResource_RegisteredProvider_DelegatesToProvider()
        {
            var manager = CreateTestManager();
            var provider = CreateTestProvider();
            manager.RegisterProvider(provider);

            manager.GetResource<Texture>("test.png");
            var hasResource = manager.HasResource<Texture>("test.png");

            Assert.IsTrue(hasResource);
            Assert.AreEqual("test.png", provider.LastCheckedKey);
        }

        [TestMethod]
        public void HasResource_UnregisteredProvider_ThrowsException()
        {
            var manager = CreateTestManager();

            try
            {
                var hasResource = manager.HasResource<Texture>("test.png");
            }
            catch (InvalidOperationException)
            {

            }
        }

        [TestMethod]
        public void HasResource_RegisteredProvider_ReturnsFalse()
        {
            var manager = CreateTestManager();
            var provider = CreateTestProvider();
            manager.RegisterProvider(provider);

            var hasResource = manager.HasResource<Texture>("tset.png");

            Assert.IsFalse(hasResource);
        }

        [TestMethod]
        public void HasResource_EmptyKey_ReturnsFalse()
        {
            var manager = CreateTestManager();
            var provider = CreateTestProvider();
            manager.RegisterProvider(provider);

            var hasResource = manager.HasResource<Texture>("");

            Assert.IsFalse(hasResource);
        }

        [TestMethod]
        public void UnloadResource_RegisteredProvider_DelegatesToProvider()
        {
            var manager = CreateTestManager();
            var provider = CreateTestProvider();
            manager.RegisterProvider(provider);

            manager.GetResource<Texture>("test.png");
            manager.UnloadResource<Texture>("test.png");

            Assert.AreEqual("test.png", provider.LastUnloadedKey);
            Assert.AreEqual(1, provider.UnloadCount);
        }

        [TestMethod]
        public void UnloadResource_UnregisteredProvider_ThrowsException()
        {
            var manager = CreateTestManager();

            try
            {
                manager.UnloadResource<Texture>("test.png");

                Assert.Fail("Ожидалось исключение InvalidOperationException");
            }
            catch (InvalidOperationException)
            {

            }
        }

        [TestMethod]
        public void UnloadProviders_CallsAllProviders()
        {
            var manager = CreateTestManager();
            var textureProvider = CreateTestProvider();
            var meshProvider = new MockResourceProvider<Mesh>(new Mesh());

            manager.RegisterProvider(textureProvider);
            manager.RegisterProvider(meshProvider);

            manager.UnloadProviders();

            Assert.AreEqual(1, textureProvider.UnloadAllCount);
            Assert.AreEqual(1, meshProvider.UnloadAllCount);
        }

        [TestMethod]
        public void UnloadProviders_NoProviders_Succeeds()
        {
            var manager = CreateTestManager();

            manager.UnloadProviders();

            // Если исключение не брошено — тест пройден
        }
    }
}
