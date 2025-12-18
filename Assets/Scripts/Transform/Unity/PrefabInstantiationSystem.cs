using Asteroids.Conversion.Unity;
using Asteroids.Transform;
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
        private PrefabReferenceAspect m_prefabReferenceAspect;
        private TransformWithReferenceAspect _transformAspect;

        private ConversionService _conversion;

        private ProtoIt _it;

        protected override void Init(IProtoSystems systems)
        {
            _world = systems.World();

            _prefabAspect = _world.Aspect<PrefabAspect>();
            _transformAspect = _world.Aspect<TransformWithReferenceAspect>();
            m_prefabReferenceAspect = _world.Aspect<PrefabReferenceAspect>();

            _conversion = systems.GetService<ConversionService>();

            _it = new ProtoIt(new[] { typeof(InstantiatePrefabRequest) });
            _it.Init(_world);
        }

        protected override void Run()
        {
            foreach (ProtoEntity eRequest in _it)
            {
                ProtoEntity prefab = _prefabAspect.Requests.Get(eRequest).Prefab;

                // Это внешний префаб, создаём новую сущность
                if (m_prefabReferenceAspect.Prefabs.Has(prefab))
                {
                    UnityEngine.Transform prefabTr = m_prefabReferenceAspect.Prefabs.Get(prefab).Prefab.transform;
                    UnityEngine.Transform instanceTr = Instantiate(prefabTr);

                    _conversion.ConvertGameObjectToEntity(instanceTr.gameObject, _world);
                }
                else
                {
                    ProtoEntity instance = _world.CloneEntity(prefab);

                    // Это не внешний префаб, есть Unity Transform
                    if (_transformAspect.Transforms.Has(prefab))
                    {
                        ref TransformReference prefabTrReference = ref _transformAspect.Transforms.Get(prefab);
                        ref TransformReference instanceTrReference = ref _transformAspect.Transforms.Get(instance);

                        ref Position instancePosition = ref _transformAspect.Positions.Get(instance);
                        instancePosition.X += 1;

                        UnityEngine.Transform prefabTr = prefabTrReference.Transform;
                        UnityEngine.Transform instanceTr = Instantiate(prefabTr);
                        instanceTrReference.Transform = instanceTr;
                    }
                }

                _prefabAspect.Requests.Del(eRequest);
            }
        }

        private UnityEngine.Transform Instantiate(UnityEngine.Transform prefab)
        {
            return Object.Instantiate(prefab, new InstantiateParameters()
            {
                originalImmutable = true,
                parent = prefab.parent,
                scene = prefab.gameObject.scene,
                worldSpace = true
            });
        }
    }
}