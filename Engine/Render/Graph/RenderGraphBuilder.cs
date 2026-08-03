using Core.Render.Data.Textures;
using Core.Render.Graph;

namespace Engine.Render.Graph
{
    public class RenderGraphBuilder : IGraphBuilder
    {
        private readonly RenderGraph graph;
        private readonly GraphNode currentNode;

        public RenderGraphBuilder(RenderGraph graph, GraphNode node)
        {
            this.graph = graph;
            this.currentNode = node;
        }

        public TextureHandle ImportExternalTarget(string name, ITarget externalTarget)
        {
            return graph.GetOrImportExternalTarget(name, externalTarget);
        }

        public TextureHandle CreateTransientTarget(string name, TargetDescription description)
        {
            return graph.GetOrCreateTransientTarget(name, description);
        }

        public TextureHandle Read(TextureHandle handle)
        {
            if (!handle.IsValid) 
                return handle;

            currentNode.Reads.Add(handle);

            return handle;
        }

        public TextureHandle Write(TextureHandle handle)
        {
            if (!handle.IsValid) 
                return handle;

            currentNode.Writes.Add(handle);

            return handle;
        }
    }
}