using Core.ECS.Components;
using Math.Vectors;

namespace Core.ECS.Components.Types
{
    public struct Fluid : IComponent
    {
        public float Density;
        public Vector3 Flow;
        public float Drag;

        public Fluid(float density, Vector3 flow, float drag)
        {
            Density = density;
            Flow = flow;
            Drag = drag;
        }

        public static Fluid Default()
        {
            return new Fluid(1, Vector3.Zero, 1);
        }
    }
}