using Core.Render.Frame;

namespace Core.ECS.Components
{
    public struct Debug(DebugMode mode) : IComponent
    {
        public DebugMode Mode = mode;
    }
}