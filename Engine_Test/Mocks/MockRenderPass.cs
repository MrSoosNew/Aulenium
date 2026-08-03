using Core.Render;
using Core.Render.Contract;

namespace Engine_Test.Mocks
{
    public class MockRenderPass : IRenderPass
    {
        public string Name => "MockPass";
        public int ExecuteCount;
        public IReadOnlyList<RenderCommand> LastCommands;
        public IFrameContext LastContext;

        public void Execute(IRenderer renderer, IReadOnlyList<RenderCommand> commands, IFrameContext context)
        {
            ExecuteCount++;
            LastCommands = commands;
            LastContext = context;
        }
    }
}