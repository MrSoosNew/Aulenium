using Core.Render.Data.Textures;

namespace Core.Render.Graph
{
    public class TexturePool : IDisposable
    {
        private readonly ITextureFactory textureFactory;
        private readonly Dictionary<TextureDescription, Stack<ITexture>> pool = new();
        private readonly List<ITexture> allTextures = new();

        public TexturePool(ITextureFactory textureFactory)
        {
            this.textureFactory = textureFactory ?? throw new ArgumentNullException(nameof(textureFactory));
        }

        public ITexture Get(in TextureDescription desc)
        {
            if (pool.TryGetValue(desc, out var stack) && stack.Count > 0)
                return stack.Pop();

            var newTexture = textureFactory.CreateTexture(desc);
            allTextures.Add(newTexture);

            return newTexture;
        }

        public void Release(ITexture texture)
        {
            if (texture == null)
                return;

            if (!pool.TryGetValue(texture.Description, out var stack))
            {
                stack = new Stack<ITexture>();
                pool[texture.Description] = stack;
            }

            stack.Push(texture);
        }

        public void Clear()
        {
            foreach (var texture in allTextures)
                texture.Dispose();

            allTextures.Clear();
            pool.Clear();
        }

        public void Dispose() => Clear();
    }
}