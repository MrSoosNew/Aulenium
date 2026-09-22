using Core.ECS.Components;
using Core.Render.Frame;

namespace Core.Content.ECS.Components
{
    public struct Debug(DebugMode mode) : IComponent
    {
        public DebugMode Mode = mode;
    }
}