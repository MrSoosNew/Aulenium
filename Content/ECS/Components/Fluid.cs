using Core.ECS.Components;
using Math.Vectors;

namespace Content.ECS.Components
{
    public struct Fluid(float density, Vector3 flow, float drag) : IComponent
    {
        public float Density = density;
        public Vector3 Flow = flow;
        public float Drag = drag;
    }
}