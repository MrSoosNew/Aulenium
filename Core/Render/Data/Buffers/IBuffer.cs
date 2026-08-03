namespace Core.Render.Data.Buffers
{
    public interface IBuffer : IDisposable
    {
        int Count { get; }
    }
}