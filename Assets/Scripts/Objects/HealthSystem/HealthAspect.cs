using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects.HealthSystem
{
    /// <summary>
    /// Аспект здоровья и компонентов урона.
    /// </summary>
    public class HealthAspect : AspectBase
    {
        [CreatePool] public ProtoPool<MaxHealth> MaxHealth;
        [CreatePool] public ProtoPool<Health> Health;
        [CreatePool] public ProtoPool<IsDeadTag> IsDeadTag;
        [CreatePool] public ProtoPool<DestroyOnDeadTag> DestroyOnDeadTag;
        [CreatePool] public ProtoPool<Invincible> Invincible;
        [CreatePool] private ProtoPool<DealDamageRequest> DealDamageRequest;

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
            return DealDamageRequest.Has(eRequest);
        }

        public (ProtoEntity source, ProtoEntity target, int damage, float? invincibilityDuration) GetDealDamageRequestData(ProtoEntity eRequest)
        {
            DealDamageRequest request = DealDamageRequest.Get(eRequest);
            return (request.Source, request.Target, request.Damage, request.InvincibilityDuration);
        }
    }
}