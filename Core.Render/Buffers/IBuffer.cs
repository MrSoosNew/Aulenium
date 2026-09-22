namespace Core.Render.Buffers
{
    public interface IBuffer : IDisposable
    {
        int Count { get; }
    }
}