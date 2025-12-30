using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Transform.Unity
{
    public class EntityDestructionSystem : SystemBase
    {
        private ProtoWorld _world;

        private EntityAspect _entityAspect;
        private TransformWithReferenceAspect _transformAspect;

        private IProtoIt _it;

        protected override void Init(IProtoSystems systems)
        {
            _world = systems.World();

            _entityAspect = _world.Aspect<EntityAspect>();
            _transformAspect = _world.Aspect<TransformWithReferenceAspect>();

            _it = _world
                .Iterator()
                .Include<DestroyEntityRequest>()
                .Create();
        }

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                DestroyEntityRequest request = _entityAspect.DestroyRequests.Get(e);

                if (_transformAspect.Transforms.Has(request.EntityToDestroy))
                {
                    TransformReference transformRef = _transformAspect.Transforms.Get(request.EntityToDestroy);
                    Object.Destroy(transformRef.Transform.gameObject);
                }

                _world.DelEntity(request.EntityToDestroy);

                if (request.EntityToDestroy != e)
                {
                    _entityAspect.DestroyRequests.Del(e);
                }
            }
        }
    }
}