using Core.Render.Frame;

namespace Core.ECS.Components.Types
{
    public struct Debug : IComponent
    {
        public string MaterialKey;
        public DebugMode Mode;

        public Debug(string materialKey, DebugMode mode)
        {
            MaterialKey = materialKey;
            Mode = mode;
        }
    }
}