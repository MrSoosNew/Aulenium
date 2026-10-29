using Core.ECS;
using Core.Math.Quaternions;
using Core.Math.Vectors;

namespace Core.Content.ECS.Components
{
    public struct Rigidbody(float mass, Vector3 velocity, Vector3 angVelocity) : IComponent
    {
        public float Mass = mass;
        public Vector3 Velocity = velocity;
        public Vector3 AngularVelocity = angVelocity;
    }

    public struct PhysicsState(Vector3 predictedPosition, Quaternion predictedRotation, Vector3 groundNormal, bool isGrounded) : IComponent
    {
        public Vector3 PredictedPosition = predictedPosition;
        public Quaternion PredictedRotation = predictedRotation;
        public Vector3 GroundNormal = groundNormal;
        public bool IsGrounded = isGrounded;
    }

    public struct GravityBody : IComponent { }

    public struct StaticBody : IComponent { }
}