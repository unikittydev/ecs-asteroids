using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Physics.Unity
{
    public class PhysicsBodyConverter : Converter
    {
        [SerializeField] private Vector2 _initialVelocity;
        [SerializeField] private float _initialTorqueDegrees;

        [Space]
        [SerializeField, Min(0f)] private float _initialRadius;
        [SerializeField, Min(0f)] private float _initialMass;
        [SerializeField, Range(0f, 1f)] private float _initialBounciness;

        protected override void Convert(in ProtoWorld world, in ProtoEntity e)
        {
            world.AddComponents(e, (ProtoEntity e, ref Velocity velocity, ref Torque torque, ref PhysicsBody physicsBody) =>
            {
                velocity.X = _initialVelocity.x;
                velocity.Y = _initialVelocity.y;

                torque.RadiansPerSecond = Mathf.Deg2Rad * _initialTorqueDegrees;

                physicsBody.Radius = _initialRadius;
                physicsBody.Mass = _initialMass;
                physicsBody.Bounciness = _initialBounciness;
            });
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, _initialRadius);
        }
    }
}