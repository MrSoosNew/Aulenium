using Core.Render.Data.Textures;

namespace Core.Render.Graph
{
    public class GraphNode(IGraphPass pass)
    {
        public IGraphPass Pass { get; } = pass;
        public HashSet<TextureHandle> Reads { get; } = [];
        public HashSet<TextureHandle> Writes { get; } = [];
        public bool HasSideEffects { get; set; }
    }
}