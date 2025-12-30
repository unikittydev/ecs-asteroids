using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class AsteroidDestructionSystem : SystemBase
    {
        private EntityAspect _entityAspect;

        private IProtoIt _it;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _entityAspect = world.Aspect<EntityAspect>();

            _it = world
                .Iterator()
                .Include<AsteroidTag, IsDeadTag>()
                .Create();
        }

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                _entityAspect.DestroyRequests.Add(e).EntityToDestroy = e;
            }
        }
    }
}