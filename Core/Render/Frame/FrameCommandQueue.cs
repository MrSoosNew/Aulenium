using System.Runtime.CompilerServices;

namespace Core.Render.Frame
{
    public class FrameCommandQueue<T> : IFrameCommandQueue<T> where T : struct, IFrameCommand
    {
        private T[] buffer = new T[128];
        private int count = 0;

        public int Count => count;

        public ref T this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ref buffer[index];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add(in T command)
        {
            if (count >= buffer.Length)
                GrowBuffer();

            buffer[count++] = command;
        }

        public ReadOnlySpan<T> GetCommands()
        {
            return buffer.AsSpan(0, count);
        }

        public void Clear()
        {
            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                Array.Clear(buffer, 0, count);

            count = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GrowBuffer()
        {
            Array.Resize(ref buffer, buffer.Length * 2);
        }
    }
}