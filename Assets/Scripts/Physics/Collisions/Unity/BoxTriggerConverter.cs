using Asteroids.Conversion.Unity;
using Leopotam.EcsProto;
using UnityEngine;
using ProtoWorldExtensions = Asteroids.Utils.ProtoWorldExtensions;

namespace Asteroids.Physics.Unity
{
    /// <summary>
    /// Конвертер бокс. триггера.
    /// </summary>
    public class BoxTriggerConverter : Converter
    {
        [SerializeField] private Vector2 _offset;
        [SerializeField] private Vector2 _size;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            ProtoWorldExtensions.AddComponents(world, e, (ref BoxTrigger trigger) =>
            {
                trigger.Offset = new Utils.Vector2(_offset.x, _offset.y);
                trigger.Extends = new Utils.Vector2(_size.x, _size.y) / 2f;
            });
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;

            Matrix4x4 oldMatrix = Gizmos.matrix;

            Vector3 position = transform.position;
            Quaternion rotation = transform.rotation;
            Vector3 center = position + rotation * new Vector3(_offset.x, _offset.y, 0f);
            Vector3 size = new Vector3(_size.x, _size.y, 0f);

            // Use matrix to apply rotation to gizmo drawing
            Gizmos.matrix = Matrix4x4.TRS(center, rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, size);

            Gizmos.matrix = oldMatrix;
        }
    }
}