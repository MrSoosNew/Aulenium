using Core.Resources.Data.Render;
using Engine.Resources.Provider;
using Engine_Test.Mocks;

namespace Engine_Test
{
    [TestClass]
    public sealed class ShaderProviderTests
    {
        private const string SampleHlslCode =
            "float4 VSMain(float3 pos : POSITION) : SV_Position\n" +
            "{\n" +
            "    return float4(pos, 1.0);\n" +
            "}";

        private static ShaderData CreateSampleMetadata() => new ShaderData
        {
            Type = ShaderType.Vertex,
            EntryPoint = "VSMain"
        };

        private static MockTextLoader CreateTextLoader(string content = SampleHlslCode) => new(content);

        private static MockJsonLoader CreateJsonLoader() => new(CreateSampleMetadata());

        private static ShaderProvider CreateProvider(MockTextLoader textLoader, MockJsonLoader jsonLoader) => new(textLoader, jsonLoader, "Assets/Shaders");

        [TestMethod]
        public void LoadResource_CallsTextLoaderWithCorrectPath()
        {
            var textLoader = CreateTextLoader();
            var jsonLoader = CreateJsonLoader();
            var provider = CreateProvider(textLoader, jsonLoader);

            provider.LoadResource("terrain.hlsl");

            var expected = Path.Combine("Assets/Shaders", "terrain.hlsl");

            Assert.AreEqual(expected, textLoader.LastPath);
        }

        [TestMethod]
        public void LoadResource_CallsJsonLoaderForMetadata()
        {
            var textLoader = CreateTextLoader();
            var jsonLoader = CreateJsonLoader();
            var provider = CreateProvider(textLoader, jsonLoader);

            provider.LoadResource("terrain.hlsl");

            var expected = Path.Combine("Assets/Shaders", "terrain.hlsl.json");

            Assert.AreEqual(expected, jsonLoader.LastPath);
        }

        [TestMethod]
        public void LoadResource_ReturnsShaderWithCorrectData()
        {
            var textLoader = CreateTextLoader();
            var jsonLoader = CreateJsonLoader();
            var provider = CreateProvider(textLoader, jsonLoader);

            var shader = provider.LoadResource("terrain.hlsl");

            Assert.AreEqual("terrain.hlsl", shader.Key);
            Assert.AreEqual(ShaderType.Vertex, shader.Data.Type);
            Assert.AreEqual("VSMain", shader.Data.EntryPoint);
            Assert.IsNotNull(shader.Source);
        }

        [TestMethod]
        public void LoadResource_SecondCall_ReturnsFromCache()
        {
            var textLoader = CreateTextLoader();
            var jsonLoader = CreateJsonLoader();
            var provider = CreateProvider(textLoader, jsonLoader);

            var first = provider.LoadResource("terrain.hlsl");
            var second = provider.LoadResource("terrain.hlsl");

            Assert.AreSame(first, second);
            Assert.AreEqual(1, textLoader.LoadCount);
            Assert.AreEqual(1, jsonLoader.LoadCount);
        }

        [TestMethod]
        public void HasResource_AfterLoad_ReturnsTrue()
        {
            var textLoader = CreateTextLoader();
            var jsonLoader = CreateJsonLoader();
            var provider = CreateProvider(textLoader, jsonLoader);

            provider.LoadResource("terrain.hlsl");

            Assert.IsTrue(provider.HasResource("terrain.hlsl"));
        }

        [TestMethod]
        public void HasResource_BeforeLoad_ReturnsFalse()
        {
            var textLoader = CreateTextLoader();
            var jsonLoader = CreateJsonLoader();
            var provider = CreateProvider(textLoader, jsonLoader);

            Assert.IsFalse(provider.HasResource("terrain.hlsl"));
        }

        [TestMethod]
        public void UnloadResource_RemovesFromCache()
        {
            var textLoader = CreateTextLoader();
            var jsonLoader = CreateJsonLoader();
            var provider = CreateProvider(textLoader, jsonLoader);

            provider.LoadResource("terrain.hlsl");
            provider.UnloadResource("terrain.hlsl");

            Assert.IsFalse(provider.HasResource("terrain.hlsl"));
        }

        [TestMethod]
        public void UnloadResources_ClearsAllCache()
        {
            var textLoader = CreateTextLoader();
            var jsonLoader = CreateJsonLoader();
            var provider = CreateProvider(textLoader, jsonLoader);

            provider.LoadResource("terrain.hlsl");
            provider.LoadResource("water.hlsl");
            provider.UnloadResources();

            Assert.IsFalse(provider.HasResource("terrain.hlsl"));
            Assert.IsFalse(provider.HasResource("water.hlsl"));
        }
    }
}