using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Physics.Unity
{
    /// <summary>
    /// Конвертер коллайдера-окружности.
    /// </summary>
    public class CircleColliderConverter : Converter
    {
        [SerializeField, Min(0f)] private float _initialRadius;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref CircleCollider collider) =>
            {
                collider.Radius = _initialRadius;
            });
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, _initialRadius);
        }
    }
}