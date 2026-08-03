namespace Core.Render.Graph
{
    public class GraphNode
    {
        public IGraphPass Pass { get; }
        public HashSet<TextureHandle> Reads { get; } = new();
        public HashSet<TextureHandle> Writes { get; } = new();

        public GraphNode(IGraphPass pass) 
        {
            Pass = pass;
        }  
    }
}