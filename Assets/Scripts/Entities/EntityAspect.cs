using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids
{
    /// <summary>
    /// Аспект сущностей.
    /// </summary>
    public class EntityAspect : AspectBase
    {
        [CreatePool] public ProtoPool<DestroyEntityRequest> DestroyRequests;
        [CreatePool] public ProtoPool<DisabledTag> DisabledTag;
        [CreatePool] public ProtoPool<SetOwnerRequest> SetOwnerRequests;
        [CreatePool] public ProtoPool<Owner> Owner;

        public void AddSetOwnerRequest(ProtoEntity eRequest, ProtoEntity owner)
        {
            World.AddComponents(eRequest, (ref SetOwnerRequest request) =>
            {
                request.Owner = owner;
            });
        }

        public bool HasSetOwnerRequest(ProtoEntity eRequest)
        {
            return SetOwnerRequests.Has(eRequest);
        }

        public ProtoEntity GetOwnerFromRequest(ProtoEntity eRequest)
        {
            return SetOwnerRequests.Get(eRequest).Owner;
        }
    }
}
