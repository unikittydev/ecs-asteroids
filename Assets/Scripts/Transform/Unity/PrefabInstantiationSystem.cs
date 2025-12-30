using Asteroids.Transform.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Prefabs.Unity
{
    public class PrefabInstantiationSystem : SystemBase
    {
        private ProtoWorld _world;

        private PrefabAspect _prefabAspect;
        private PrefabReferenceAspect _prefabReferenceAspect;
        private TransformWithReferenceAspect _transformAspect;

        private ConversionService _conversion;

        private IProtoIt _it;

        protected override void Init(IProtoSystems systems)
        {
            _world = systems.World();

            _prefabAspect = _world.Aspect<PrefabAspect>();
            _transformAspect = _world.Aspect<TransformWithReferenceAspect>();
            _prefabReferenceAspect = _world.Aspect<PrefabReferenceAspect>();

            _conversion = systems.GetService<ConversionService>();

            _it = _world
                .Iterator()
                .Include<InstantiatePrefabRequest>()
                .Create();
        }

        protected override void Run()
        {
            foreach (ProtoEntity eRequest in _it)
            {
                ProtoEntity prefab = _prefabAspect.InstantiateRequests.Get(eRequest).Prefab;
                ProtoEntity instance;

                // Это внешний префаб, создаём новую сущность
                if (_prefabReferenceAspect.Prefabs.Has(prefab))
                {
                    UnityEngine.Transform prefabTr = _prefabReferenceAspect.Prefabs.Get(prefab).Prefab.transform;
                    UnityEngine.Transform instanceTr;

                    if (_prefabAspect.SetTransformRequests.Has(eRequest))
                    {
                        ref SetTransformRequest setTransformRequest = ref _prefabAspect.SetTransformRequests.Get(eRequest);
                        instanceTr = Instantiate(prefabTr,
                            TransformUtils.PositionToVector3(setTransformRequest.Position),
                            TransformUtils.RotationToQuaternion(setTransformRequest.Radians));

                        _prefabAspect.SetTransformRequests.Del(eRequest);
                    }
                    else
                    {
                        instanceTr = Instantiate(prefabTr);
                    }

                    instance = _conversion.ConvertGameObjectToEntity(_world, instanceTr.gameObject);
                }
                else
                {
                    instance = _world.CloneEntity(prefab);

                    // Это не внешний префаб, есть Unity Transform
                    if (_transformAspect.Transforms.Has(prefab))
                    {
                        ref TransformReference prefabTrReference = ref _transformAspect.Transforms.Get(prefab);
                        ref TransformReference instanceTrReference = ref _transformAspect.Transforms.Get(instance);

                        UnityEngine.Transform prefabTr = prefabTrReference.Transform;
                        UnityEngine.Transform instanceTr = Instantiate(prefabTr);
                        instanceTrReference.Transform = instanceTr;
                    }
                }

                _prefabAspect.InstantiateRequests.Del(eRequest);
            }
        }

        private UnityEngine.Transform Instantiate(UnityEngine.Transform prefab)
        {
            return Object.Instantiate(prefab);
        }

        private UnityEngine.Transform Instantiate(UnityEngine.Transform prefab, Vector3 position, Quaternion rotation)
        {
            return Object.Instantiate(prefab, position, rotation);
        }
    }
}