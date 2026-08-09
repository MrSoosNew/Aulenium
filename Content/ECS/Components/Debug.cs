using Core.ECS.Components;
using Core.Render.Frame;

namespace Content.ECS.Components
{
    public struct Debug(string materialKey, DebugMode mode) : IComponent
    {
        public string MaterialKey = materialKey;
        public DebugMode Mode = mode;
    }
}