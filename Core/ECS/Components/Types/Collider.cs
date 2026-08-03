using Core.ECS.Components;
using Math.Vectors;

namespace Core.ECS.Components.Types
{
    public struct BoxCollider : IComponent
    {
        public Vector3 Center;
        public Vector3 Size;
        public float Margin;

        public BoxCollider(Vector3 size, Vector3 center, float margin)
        {
            Center = center;
            Size = size;
            Margin = margin;
        }

        public static BoxCollider Default()
        {
            return new BoxCollider(Vector3.One, Vector3.Zero, 0.01f);
        }
    }

    public struct SphereCollider : IComponent
    { 
        public Vector3 Center;
        public float Radius;
        public float Margin;

        public SphereCollider(float radius, Vector3 center, float margin)
        {
            Center = center;
            Radius = radius;
            Margin = margin;
        }

        public static SphereCollider Default()
        {
            return new SphereCollider(1, Vector3.Zero, 0.01f);
        }
    }
}