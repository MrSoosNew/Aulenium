using Core.Render;
using Engine.Render;
using Engine_Test.Mocks;

namespace Engine_Test
{
    [TestClass]
    public sealed class RenderPipelineTests
    {
        private MockRenderer renderer;
        private RenderPipeline renderPipeline;
        private List<RenderCommand> renderCommands;
        private MockRenderContext renderContext;

        [TestInitialize]
        public void Setup()
        {
            renderer = new MockRenderer();
            renderPipeline = new RenderPipeline(renderer);
            renderCommands = new List<RenderCommand>();
            renderContext = new MockRenderContext();
        }

        [TestMethod]
        public void Execute_CallsRendererMethodsInOrder()
        {
            renderPipeline.Execute(renderCommands, renderContext);

            Assert.AreEqual(1, renderer.BeginFrameCount);
            Assert.AreEqual(1, renderer.EndFrameCount);
            Assert.AreEqual(1, renderer.PresentCount);
        }

        [TestMethod]
        public void Execute_CallsPasses()
        {
            var pass1 = new MockRenderPass();
            var pass2 = new MockRenderPass();

            renderPipeline.AddPass(pass1);
            renderPipeline.AddPass(pass2);

            renderPipeline.Execute(renderCommands, renderContext);

            Assert.AreEqual(1, pass1.ExecuteCount);
            Assert.AreEqual(1, pass2.ExecuteCount);
            Assert.AreSame(renderCommands, pass1.LastCommands);
            Assert.AreSame(renderContext, pass1.LastContext);
        }

        [TestMethod]
        public void Execute_EmptyPassList_StillCallsRenderer()
        {
            renderPipeline.Execute(renderCommands, renderContext);

            Assert.AreEqual(1, renderer.BeginFrameCount);
        }
    }
}