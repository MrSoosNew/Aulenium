using Core.Render.Graph;

namespace Engine.Render.Graph
{
    public class SortContext
    {
        private readonly IReadOnlyList<GraphNode> nodes;
        private readonly Dictionary<TextureHandle, List<GraphNode>> producers = new();
        private readonly HashSet<GraphNode> visiting = new();
        private readonly HashSet<GraphNode> visited = new();
        private readonly List<GraphNode> sorted = new();

        public SortContext(IReadOnlyList<GraphNode> nodes)
        {
            this.nodes = nodes;
        }

        public List<GraphNode> Execute()
        {
            BuildProducerIndex();

            foreach (var node in nodes)
                VisitNode(node);

            return sorted;
        }

        private void BuildProducerIndex()
        {
            foreach (var node in nodes)
            {
                foreach (var writeHandle in node.Writes)
                {
                    if (!producers.TryGetValue(writeHandle, out var producerList))
                    {
                        producerList = new List<GraphNode>();
                        producers[writeHandle] = producerList;
                    }
                    producerList.Add(node);
                }
            }
        }

        private void VisitNode(GraphNode node)
        {
            if (visited.Contains(node))
                return;

            if (visiting.Contains(node))
            {
                throw new InvalidOperationException(
                    $"Обнаружена циклическая зависимость в RenderGraph! Пасс '{node.Pass.Name}' участвует в петле зависимостей");
            }

            visiting.Add(node);

            foreach (var readHandle in node.Reads)
            {
                if (producers.TryGetValue(readHandle, out var producerNodes))
                {
                    foreach (var producer in producerNodes)
                    {
                        if (producer != node)
                            VisitNode(producer);
                    }
                }
            }

            visiting.Remove(node);
            visited.Add(node);
            sorted.Add(node);
        }
    }
}