namespace Core.Render.Data.Textures
{
    public interface ITargetPool : IDisposable
    {
        ITarget Get(TargetDescription description, int renderWidth, int renderHeight);
        void Release(ITarget target);
        void Clear();
    }
}