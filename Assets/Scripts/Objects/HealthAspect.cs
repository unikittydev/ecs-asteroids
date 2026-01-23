using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class HealthAspect : AspectBase
    {
        [CreatePool] public ProtoPool<MaxHealth> MaxHealth;
        [CreatePool] public ProtoPool<Health> Health;
        [CreatePool] public ProtoPool<DealDamageRequest> DealDamageRequests;
        [CreatePool] public ProtoPool<IsDeadTag> IsDeadTags;
        [CreatePool] public ProtoPool<DestroyOnDeadTag> DestroyOnDeadTags;
        [CreatePool] public ProtoPool<Invincible> Invincible;
    }
}