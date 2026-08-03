using System.Runtime.CompilerServices;

namespace Infrastructure.Render.DirectX11.Data.Buffers
{
    public class D3D11ConstantBufferWriter
    {
        private readonly byte[] buffer;
        private int offset;

        public D3D11ConstantBufferWriter(int sizeInBytes)
        {
            buffer = new byte[sizeInBytes];
            offset = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteStructure<T>(in T structure) where T : unmanaged
        {
            int size = Unsafe.SizeOf<T>();

            if (offset + size > buffer.Length)
                throw new InvalidOperationException($"Буфер переполнен: требуется {size} байт, но доступно {buffer.Length - offset}");

            Unsafe.WriteUnaligned(ref buffer[offset], structure);
            offset += size;
        }

        public byte[] GetBytes() => buffer;

        public void Reset() => offset = 0;
    }
}