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

        public TextureHandle ImportExternalTexture(string name, ITexture externalTexture)
        {
            return graph.GetOrImportExternalTexture(name, externalTexture);
        }

        public TextureHandle CreateTransientTexture(string name, in TextureDescription description)
        {
            return graph.GetOrCreateTransientTexture(name, description);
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