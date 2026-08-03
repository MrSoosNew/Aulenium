using Core.Render.Data.Textures;
using Core.Render.Frame;

namespace Core.Render.Graph
{
    public interface IRenderGraph
    {
        public void AddPass(IGraphPass pass);
        public void RemovePass(string passName);
        public void Execute(FrameStorage frameStorage);
        public TextureHandle GetOrCreateTransientTarget(string name, TargetDescription description);
        public TextureHandle GetOrImportExternalTarget(string name, ITarget externalTarget);
    }
}