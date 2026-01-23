using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public struct DealDamageRequest
    {
        public ProtoEntity Source;
        public ProtoEntity Target;
        public int Damage;
        public float? InvincibilityDuration;
    }
}