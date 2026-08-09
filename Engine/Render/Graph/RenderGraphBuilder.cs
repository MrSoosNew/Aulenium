using Core.Render.Data.Textures;
using Core.Render.Graph;

namespace Engine.Render.Graph
{
    public class RenderGraphBuilder(RenderGraph graph, GraphNode node) : IGraphBuilder
    {
        public TextureHandle CreateTransientTexture(string name, in TextureDescription description)
        {
            return graph.CreateTransientTexture(name, description);
        }

        public TextureHandle GetTransientTexture(string name)
        {
            return graph.GetTransientTexture(name);
        }

        public TextureHandle ImportExternalTexture(string name, ITexture externalTexture)
        {
            ArgumentNullException.ThrowIfNull(externalTexture);

            return graph.ImportExternalTexture(name, externalTexture);
        }

        public TextureHandle GetExternalTexture(string name)
        {
            return graph.GetExternalTexture(name);
        }

        public TextureHandle Read(TextureHandle handle)
        {
            if (!handle.IsValid)
                return handle;

            node.Reads.Add(handle);
            return handle;
        }

        public TextureHandle Write(TextureHandle handle)
        {
            if (!handle.IsValid)
                return handle;

            node.Writes.Add(handle);
            return handle;
        }

        public void NeverCull()
        {
            node.HasSideEffects = true;
        }
    }
}