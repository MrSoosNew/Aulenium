namespace Core.Render.Device
{
    public readonly struct RenderAdapterInfo
    {
        public string Name { get; init; }
        public uint VendorId { get; init; }
        public uint DeviceId { get; init; }
        public bool IsDiscrete { get; init; }
        public int VideoMemoryMB { get; init; }
        public double VideoMemoryGB { get; init; }

        public override string ToString()
        {
            var adapterType = IsDiscrete ? "Discrete" : "Integrated";
            return $"{Name}, {GetVendorName()} (0x{VendorId:X4}), {adapterType}, {VideoMemoryGB:F2} GB ({VideoMemoryMB} MB)";
        }

        public string GetVendorName()
        {
            return VendorId switch
            {
                0x10DE => "NVIDIA",
                0x1002 => "AMD",
                0x8086 => "Intel",
                0x1414 => "Microsoft",
                _ => $"Unknown (0x{VendorId:X4})"
            };
        }
    }
}