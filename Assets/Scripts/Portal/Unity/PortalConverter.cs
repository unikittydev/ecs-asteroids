using Asteroids.Conversion.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;

namespace Asteroids.Portal.Unity
{
    public class PortalConverter : Converter
    {
        [SerializeField] private Camera _camera;

        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref PortalBoundsAABB bounds) =>
            {
                bounds.CenterX = transform.position.x;
                bounds.CenterY = transform.position.y;

                Vector2 size = GetPortalSize();
                bounds.ExtendsX = size.x / 2f;
                bounds.ExtendsY = size.y / 2f;
            });
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(transform.position, GetPortalSize());
        }

        private Vector2 GetPortalSize()
        {
            if (!_camera) return Vector2.zero;

            float aspectRatio = (float)Screen.currentResolution.width / Screen.currentResolution.height;
            float height = _camera.orthographicSize * 2f;

            return new Vector2(height * aspectRatio, height);
        }
    }
}
