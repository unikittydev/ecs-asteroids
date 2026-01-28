using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Transform.Unity
{
    /// <summary>
    /// Система уничтожения сущностей.
    /// </summary>
    public class EntityDestructionSystem : SystemBase
    {
        [GetAspect] private EntityAspect _entityAspect;
        [GetAspect] private TransformWithReferenceAspect _transformAspect;

        private IProtoIt _it = ProtoIterator
            .Include<DestroyEntityRequest>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                DestroyEntityRequest request = _entityAspect.DestroyEntityRequest.Get(e);

                if (_transformAspect.TransformReference.Has(request.EntityToDestroy))
                {
                    TransformReference transformRef = _transformAspect.TransformReference.Get(request.EntityToDestroy);
                    Object.Destroy(transformRef.Transform.gameObject);
                }

                World.DelEntity(request.EntityToDestroy);

                if (request.EntityToDestroy != e)
                {
                    _entityAspect.DestroyEntityRequest.Del(e);
                }
            }
        }
    }
}