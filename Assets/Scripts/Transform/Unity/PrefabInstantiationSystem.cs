using Asteroids.Conversion.Unity;
using Asteroids.Physics;
using Asteroids.Transform;
using Asteroids.Transform.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Prefabs.Unity
{
    public class PrefabInstantiationSystem : SystemBase
    {
        [GetAspect] private PrefabAspect _prefabAspect;
        [GetAspect] private PhysicsBodyAspect _physicsBodyAspect;
        [GetAspect] private PrefabReferenceAspect _prefabReferenceAspect;
        [GetAspect] private TransformWithReferenceAspect _transformAspect;

        private IProtoIt _it = ProtoIterator
            .Include<InstantiatePrefabRequest>()
            .Create();

        private ConversionService _conversion;

        protected override void Init(IProtoSystems systems)
        {
            _conversion = systems.GetService<ConversionService>();
        }

        protected override void Run()
        {
            foreach (ProtoEntity eRequest in _it)
            {
                SetTransformRequest setTransformRequest = _prefabAspect.SetTransformRequests.Get(eRequest);
                ProtoEntity prefab = _prefabAspect.InstantiateRequests.Get(eRequest).Prefab;
                ProtoEntity instance;

                // Это внешний префаб, создаём новую сущность
                if (_prefabReferenceAspect.Prefabs.Has(prefab))
                {
                    UnityEngine.Transform prefabTr = _prefabReferenceAspect.Prefabs.Get(prefab).Prefab.transform;
                    UnityEngine.Transform instanceTr;

                    if (_prefabAspect.SetTransformRequests.Has(eRequest))
                    {
                        instanceTr = Instantiate(prefabTr,
                            TransformUtils.PositionToVector3(setTransformRequest.Position),
                            TransformUtils.RotationToQuaternion(setTransformRequest.Radians));

                        _prefabAspect.SetTransformRequests.Del(eRequest);
                    }
                    else
                    {
                        instanceTr = Instantiate(prefabTr);
                    }

                    instance = _conversion.ConvertGameObjectToEntity(World, instanceTr.gameObject.GetComponent<GameObjectConverter>());
                }
                else
                {
                    instance = World.CloneEntity(prefab);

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
                if (setTransformRequest.Parent.HasValue)
                {
                    ref Parent parent = ref _transformAspect.Parents.Add(instance);
                    parent.Value = setTransformRequest.Parent.Value;
                }

                if (_physicsBodyAspect.SetVelocitiesRequests.Has(eRequest))
                {
                    SetVelocitiesRequest setVelocitiesRequest = _physicsBodyAspect.SetVelocitiesRequests.Get(eRequest);
                    ref Velocity velocity = ref _physicsBodyAspect.Velocities.Get(instance);
                    ref Torque torque = ref _physicsBodyAspect.Torques.Get(instance);

                    velocity.Value = setVelocitiesRequest.InitialVelocity;
                    torque.RadiansPerSecond = setVelocitiesRequest.InitialTorque;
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