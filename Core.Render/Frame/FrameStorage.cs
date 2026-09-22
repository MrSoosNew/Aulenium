namespace Core.Render.Frame
{
    public class FrameStorage
    {
        private readonly Dictionary<Type, IFrameCommandQueue> queues = [];

        public IFrameCommandQueue<T> GetQueue<T>() where T : struct, IFrameCommand
        {
            var type = typeof(T);
            if (!queues.TryGetValue(type, out var queue))
            {
                queue = new FrameCommandQueue<T>();
                queues[type] = queue;
            }

            return (IFrameCommandQueue<T>)queue;
        }

        public void Clear()
        {
            foreach (var queue in queues.Values)
                queue.Clear();
        }
    }
}