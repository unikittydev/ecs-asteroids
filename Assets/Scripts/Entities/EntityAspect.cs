using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids
{
    /// <summary>
    /// Аспект сущностей.
    /// </summary>
    public class EntityAspect : AspectBase
    {
        [CreatePool] public ProtoPool<DestroyEntityRequest> DestroyEntityRequest;
        [CreatePool] public ProtoPool<DisabledTag> DisabledTag;
        [CreatePool] public ProtoPool<SetOwnerRequest> SetOwnerRequest;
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
            return SetOwnerRequest.Has(eRequest);
        }

        public ProtoEntity GetOwnerFromRequest(ProtoEntity eRequest)
        {
            return SetOwnerRequest.Get(eRequest).Owner;
        }
    }
}
