using Core.Render.Data.Buffers;
using Core.Resources.Data.Geometries;
using Math.Color;
using Math.Vectors;
using System.Runtime.InteropServices;
using Vortice;
using Vortice.Direct3D11;

namespace Infrastructure.Render.DirectX11.Data.Buffers
{
    public class D3D11BufferFactory : IBufferFactory
    {
        private readonly ID3D11Device device;
        private readonly ID3D11DeviceContext context;

        public D3D11BufferFactory(ID3D11Device device, ID3D11DeviceContext context)
        {
            this.device = device;
            this.context = context;
        }

        public IBuffer CreateVertexBuffer(Vertex[] vertices)
        {
            int size = Marshal.SizeOf<Vertex>() * vertices.Length;
            using var stream = new DataStream(size, true, true);
            stream.WriteRange(vertices);
            stream.Position = 0;

            var desc = new BufferDescription(
                (uint)size,
                BindFlags.VertexBuffer,
                ResourceUsage.Default,
                CpuAccessFlags.None,
                ResourceOptionFlags.None,
                0
            );

            return new D3D11Buffer(device.CreateBuffer(desc, stream.BasePointer), vertices.Length);
        }

        public IBuffer CreateIndexBuffer(int[] indices)
        {
            int size = sizeof(int) * indices.Length;
            using var stream = new DataStream(size, true, true);
            stream.WriteRange(indices);
            stream.Position = 0;

            var desc = new BufferDescription(
                (uint)size,
                BindFlags.IndexBuffer,
                ResourceUsage.Default,
                CpuAccessFlags.None,
                ResourceOptionFlags.None,
                0
            );

            return new D3D11Buffer(device.CreateBuffer(desc, stream.BasePointer), indices.Length);
        }

        public IBuffer CreateConstantBuffer(int sizeInBytes)
        {
            int alignedSize = (sizeInBytes + 15) & ~15;

            var desc = new BufferDescription(
                (uint)alignedSize,
                BindFlags.ConstantBuffer,
                ResourceUsage.Dynamic,
                CpuAccessFlags.Write,
                ResourceOptionFlags.None,
                0
            );

            return new D3D11Buffer(device.CreateBuffer(desc), alignedSize);
        }

        public IBuffer CreateFullscreenTriangleBuffer()
        {
            var vertices = new[]
            {
                new Vertex(new Vector3(-1, -1, 0), Vector3.Zero, Vector3.UnitY, new Vector2(0, 1), Color32.White),
                new Vertex(new Vector3(3, -1, 0), Vector3.Zero, Vector3.UnitY, new Vector2(2, 1), Color32.White),
                new Vertex(new Vector3(-1, 3, 0), Vector3.Zero, Vector3.UnitY, new Vector2(0, -1), Color32.White)
            };

            var buffer = CreateVertexBuffer(vertices);

            return buffer;
        }

        public IBuffer Update(IBuffer buffer, byte[] data)
        {
            if (data == null || data.Length == 0)
                return buffer;

            var dataBox = context.Map((buffer as D3D11Buffer).Buffer, 0, MapMode.WriteDiscard, MapFlags.None);
            Marshal.Copy(data, 0, dataBox.DataPointer, data.Length);
            context.Unmap((buffer as D3D11Buffer).Buffer, 0);

            return buffer;
        }
    }
}