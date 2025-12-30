using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;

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

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref Velocity velocity, ref Torque torque, ref PhysicsBody physicsBody) =>
            {
                velocity.Value = new Utils.Vector2(_initialVelocity.x, _initialVelocity.y);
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