using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class HealthAspect : AspectBase
    {
        [CreatePool] public ProtoPool<MaxHealth> MaxHealth;
        [CreatePool] public ProtoPool<Health> Health;
        [CreatePool] public ProtoPool<IsDeadTag> IsDeadTags;
        [CreatePool] public ProtoPool<DestroyOnDeadTag> DestroyOnDeadTags;
        [CreatePool] public ProtoPool<Invincible> Invincible;
        [CreatePool] private ProtoPool<DealDamageRequest> DealDamageRequests;

        public void AddDealDamageRequest(ProtoEntity eRequest, ProtoEntity source, ProtoEntity target, int damage, float? invincibilityDuration = null)
        {
            World.AddComponents(eRequest, (ref DealDamageRequest request) =>
            {
                request.Source = source;
                request.Target = target;
                request.Damage = damage;
                request.InvincibilityDuration = invincibilityDuration;
            });
        }

        public bool HasDealDamageRequest(ProtoEntity eRequest)
        {
            return DealDamageRequests.Has(eRequest);
        }

        public (ProtoEntity source, ProtoEntity target, int damage, float? invincibilityDuration) GetDealDamageRequestData(ProtoEntity eRequest)
        {
            DealDamageRequest request = DealDamageRequests.Get(eRequest);
            return (request.Source, request.Target, request.Damage, request.InvincibilityDuration);
        }
    }
}