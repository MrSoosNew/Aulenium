using Core.Render.Device;
using Vortice.DXGI;

namespace Platform.Render.DirectX11
{
    public class D3D11Adapter : IRenderAdapter
    {
        private readonly IDXGIAdapter1 adapter;

        public IDXGIAdapter1 NativeAdapter => adapter;

        public RenderAdapterInfo Info { get; }

        public D3D11Adapter(IDXGIAdapter1 adapter)
        {
            this.adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));
            Info = CreateAdapterInfo(adapter);
        }

        public void Dispose()
        {
            adapter?.Dispose();
        }

        private static RenderAdapterInfo CreateAdapterInfo(IDXGIAdapter1 adapter)
        {
            var desc = adapter.Description1;
            var vramMb = (int)(desc.DedicatedVideoMemory.Value / (1024 * 1024));
            var vramGb = vramMb / 1024.0;
            var isDiscrete = desc.DedicatedVideoMemory > 0 && desc.DedicatedSystemMemory == 0;

            return new RenderAdapterInfo
            {
                Name = desc.Description,
                VendorId = desc.VendorId,
                DeviceId = desc.DeviceId,
                IsDiscrete = isDiscrete,
                VideoMemoryMB = vramMb,
                VideoMemoryGB = vramGb
            };
        }
    }
}