using Core.ECS;
using Core.Math.Vectors;

namespace Core.Content.ECS.Components
{
    public struct BoxCollider(Vector3 size, Vector3 center, float margin) : IComponent
    {
        public Vector3 Center = center;
        public Vector3 Size = size;
        public float Margin = margin;
    }

    public struct SphereCollider(float radius, Vector3 center, float margin) : IComponent
    { 
        public Vector3 Center = center;
        public float Radius = radius;
        public float Margin = margin;
    }
}