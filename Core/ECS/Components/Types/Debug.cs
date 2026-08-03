using Core.ECS.Components;
using Core.Render.Frame;

namespace Core.ECS.Components.Types
{
    public struct Debug : IComponent
    {
        public string MaterialKey;
        public DebugMode Mode;
        public RenderQueue Queue;

        public Debug(string materialKey, DebugMode mode, RenderQueue queue)
        {
            MaterialKey = materialKey;
            Mode = mode;
            Queue = queue;
        }

        public static Debug Default()
        {
            return new Debug("default", DebugMode.Depth, RenderQueue.Overlay);
        }
    }
}