using System.Runtime.CompilerServices;

namespace Infrastructure.Render.DirectX11.Data.Buffers
{
    public class D3D11ConstantBufferWriter(D3D11Buffer data)
    {
        private readonly byte[] dataBytes = new byte[data.Buffer.Description.ByteWidth];
        private int offset = 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteStructure<T>(in T structure) where T : unmanaged
        {
            int size = Unsafe.SizeOf<T>();

            if (offset + size > dataBytes.Length)
                throw new InvalidOperationException($"Буфер переполнен: требуется {size} байт, но доступно {dataBytes.Length - offset}");

            Unsafe.WriteUnaligned(ref dataBytes[offset], structure);
            offset += size;
        }

        public byte[] GetBytes() => dataBytes;

        public void Reset() => offset = 0;
    }
}