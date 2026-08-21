namespace Core.Render.Frame
{
    public interface IFrameCommandQueue
    {
        public int Count { get; }
        public void Clear();
    }

    public interface IFrameCommandQueue<T> : IFrameCommandQueue where T : struct, IFrameCommand
    {
        public ReadOnlySpan<T> GetCommands();
        public void Add(in T command);
        public ref T this[int index] { get; }
    }
}