using Core.ECS.Components;
using Math.Quaternions;
using Math.Vectors;

namespace Core.ECS.Components.Types
{
    public struct Rigidbody : IComponent
    {
        public float Mass;
        public Vector3 Velocity;
        public Vector3 AngularVelocity;

        public Rigidbody(float mass, Vector3 velocity, Vector3 angVelocity)
        {
            Mass = mass;
            Velocity = velocity;
            AngularVelocity = angVelocity;
        }

        public static Rigidbody Default()
        { 
            return new Rigidbody(1, Vector3.Zero, Vector3.Zero);
        } 
    }

    public struct PhysicsState : IComponent
    {
        public Vector3 PredictedPosition;
        public Quaternion PredictedRotation;
        public Vector3 GroundNormal;
        public bool IsGrounded;

        public PhysicsState(Vector3 predictedPosition, Quaternion predictedRotation, Vector3 groundNormal, bool isGrounded)
        {
            PredictedPosition = predictedPosition;
            PredictedRotation = predictedRotation;
            GroundNormal = groundNormal;
            IsGrounded = isGrounded;
        }

        public static PhysicsState Default()
        {
            return new PhysicsState(Vector3.Zero, Quaternion.Identity, Vector3.Zero, true);
        }
    }

    public struct GravityBody : IComponent { }

    public struct StaticBody : IComponent { }
}