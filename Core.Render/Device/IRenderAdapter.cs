namespace Core.Render.Device
{
    public interface IRenderAdapter : IDisposable
    {
        RenderAdapterInfo Info { get; }
    }
}