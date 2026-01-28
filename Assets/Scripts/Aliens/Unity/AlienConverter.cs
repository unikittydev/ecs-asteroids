using Asteroids.Conversion.Unity;
using Asteroids.Objects;
using Asteroids.Objects.HealthSystem;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Aliens.Unity
{
    /// <summary>
    /// Конвертер летающих тарелок.
    /// </summary>
    public class AlienConverter : Converter
    {
        [SerializeField] private float _velocity;
        [SerializeField] private float _velocityEaseSpeed;
        [SerializeField] private float _avoidRadius;
        [SerializeField] private float _avoidWeight;
        [SerializeField] private float _chaseWeight;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref AlienTag _, ref ObstacleTag _, ref DestroyOnDeadTag _, ref AlienBrain brain, ref AlienMovement movement) =>
            {
                brain.Radius = _avoidRadius;
                brain.AvoidWeight = _avoidWeight;
                brain.ChaseWeight = _chaseWeight;

                movement.MaxVelocity = _velocity;
                movement.EaseSpeed = _velocityEaseSpeed;
            });
        }
    }
}
