using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Prefabs
{
    public struct SetTransformRequest
    {
        public ProtoEntity? Parent;
        public Vector2 Position;
        public float Radians;
    }
}