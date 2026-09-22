using Core.Render.Graph;

namespace Engine.Render.Graph
{
    public static class RenderGraphSorter
    {
        public static List<GraphNode> Sort(IReadOnlyList<GraphNode> nodes)
        {
            if (nodes == null || nodes.Count == 0)
                return [];

            var context = new GraphSortContext(nodes);

            return context.Execute();
        }
    }
}