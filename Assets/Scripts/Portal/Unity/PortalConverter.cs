using Asteroids.Conversion.Unity;
using Asteroids.Transform.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;
using Vector2 = Asteroids.Utils.Vector2;

namespace Asteroids.Portal.Unity
{
    /// <summary>
    /// Конвертер портала.
    /// </summary>
    public class PortalConverter : Converter
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private float _portalScale = 1f;
        [SerializeField] private int _portalId = 0;

        [SerializeField] private Color _debugColor = Color.blue;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref PortalAABB bounds, ref PortalId portalId) =>
            {
                bounds.Center = TransformUtils.Vector3ToPosition(transform.position);

                Vector2 size = GetPortalSize();
                bounds.Extents = size / 2f;

                portalId.Id = _portalId;
            });
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = _debugColor;
            Gizmos.DrawWireCube(transform.position, TransformUtils.PositionToVector3(GetPortalSize()));
        }

        private Vector2 GetPortalSize()
        {
            if (!_camera) return Vector2.Zero;

            float aspectRatio = (float)Screen.currentResolution.width / Screen.currentResolution.height;
            float height = _camera.orthographicSize * 2f;

            return new Vector2(height * aspectRatio, height) * _portalScale;
        }
    }
}
