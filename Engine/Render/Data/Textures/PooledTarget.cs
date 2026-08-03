using Core.Render.Data.Textures;

namespace Engine.Render.Data.Textures
{
    public readonly struct PooledTarget : IDisposable
    {
        public ITarget Target { get; }

        private readonly ITargetPool pool;

        public PooledTarget(ITargetPool pool, ITarget target)
        {
            this.pool = pool;
            Target = target;
        }

        public void Dispose()
        {
            pool?.Release(Target);
        }
    }
}