using Core.ECS.Components;

namespace Core.ECS.Components.Types
{
    public struct MeshRenderer : IComponent
    {
        public string MeshKey;

        public MeshRenderer(string meshKey)
        {
            MeshKey = meshKey;
        }

        public static MeshRenderer Default()
        {
            return new MeshRenderer("default");
        }
    }

    public struct MaterialRenderer : IComponent
    {
        public string MaterialKey;

        public MaterialRenderer(string materialKey)
        {
            MaterialKey = materialKey;
        }

        public static MaterialRenderer Default()
        {
            return new MaterialRenderer("default");
        }
    }

    public struct ShadowCaster : IComponent { }

    public struct ShadowReceiver : IComponent { }
}