using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Objects
{
    public class DeathSystem : SystemBase
    {
        [GetAspect] private EntityAspect _entityAspect;

        private IProtoIt _it = ProtoIterator
            .Include<IsDeadTag, DestroyOnDeadTag>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                _entityAspect.DestroyRequests.Add(e).EntityToDestroy = e;
            }
        }
    }
}