using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class AsteroidAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            _world.CreateAndAddPool<AsteroidTag>();
        }

        public void PostInit()
        {

        }

        public ProtoWorld World()
        {
            return _world;
        }
    }

    public class HealthAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<MaxHealth> MaxHealth;
        public ProtoPool<Health> Health;
        public ProtoPool<DealDamageRequest> DealDamageRequests;
        public ProtoPool<IsDeadTag> IsDeadTags;

        public void Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            MaxHealth = _world.CreateAndAddPool<MaxHealth>();
            Health = _world.CreateAndAddPool<Health>();
            DealDamageRequests = _world.CreateAndAddPool<DealDamageRequest>();
            IsDeadTags = _world.CreateAndAddPool<IsDeadTag>();
        }

        public void PostInit()
        {

        }

        public ProtoWorld World()
        {
            return _world;
        }
    }
}