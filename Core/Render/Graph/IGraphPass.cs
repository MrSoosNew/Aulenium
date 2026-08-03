using Core.Render.Frame;

namespace Core.Render.Graph
{
    public interface IGraphPass
    {
        string Name { get; }
        void Setup(IGraphBuilder builder);
        void Execute(GraphContext context, FrameStorage frameStorage);
    }
}