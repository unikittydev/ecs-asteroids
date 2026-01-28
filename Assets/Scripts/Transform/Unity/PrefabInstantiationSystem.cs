using Asteroids.Conversion.Unity;
using Asteroids.Physics;
using Asteroids.Transform;
using Asteroids.Transform.Unity;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;
using Vector2 = Asteroids.Utils.Vector2;

namespace Asteroids.Prefabs.Unity
{
    /// <summary>
    /// Система инстанцирования префабов.
    /// </summary>
    public class PrefabInstantiationSystem : SystemBase
    {
        [GetAspect] private PrefabAspect _prefabAspect;
        [GetAspect] private PhysicsAspect _physicsAspect;
        [GetAspect] private PrefabReferenceAspect _prefabReferenceAspect;
        [GetAspect] private TransformWithReferenceAspect _transformAspect;
        [GetAspect] private EntityAspect _entityAspect;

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
                ProtoEntity instance;
                if (_prefabAspect.HasSetTransformRequest(eRequest))
                {
                    (Vector2 position, float radians, ProtoEntity? parent) = _prefabAspect.GetTransformRequestData(eRequest);
                    instance = InstantiateWithSetTransform(eRequest, position, radians, parent);
                }
                else
                {
                    instance = InstantiateWithoutSetTransform(eRequest);
                }

                if (_physicsAspect.HasSetVelocitiesRequest(eRequest))
                {
                    (Vector2 initialVelocity, float initialTorque) = _physicsAspect.GetVelocitiesRequestData(eRequest);
                    ref Velocity velocity = ref _physicsAspect.Velocities.Get(instance);
                    ref Torque torque = ref _physicsAspect.Torques.Get(instance);

                    velocity.Value = initialVelocity;
                    torque.RadiansPerSecond = initialTorque;
                }

                if (_entityAspect.HasSetOwnerRequest(eRequest))
                {
                    ProtoEntity ownerE = _entityAspect.GetOwnerFromRequest(eRequest);
                    ref Owner owner = ref _entityAspect.Owner.Add(instance);
                    owner.Value = ownerE;
                }

                World.DelEntity(eRequest);
            }
        }

        private ProtoEntity InstantiateWithSetTransform(in ProtoEntity eRequest, Vector2 requestPosition, float requestRadians, ProtoEntity? requestParent)
        {
            ProtoEntity prefab = _prefabAspect.GetPrefabFromRequest(eRequest);
            ProtoEntity instance;

            // Считаем мировую позицию и вращение
            Vector2 position = requestPosition;
            float rotation = requestRadians;

            if (requestParent.HasValue)
            {
                ProtoEntity parentE = requestParent.Value;
                if (_transformAspect.Positions.Has(parentE) && _transformAspect.Rotations.Has(parentE))
                {
                    Vector2 parentPosition = _transformAspect.Positions.Get(parentE).Value;
                    float parentRotation = _transformAspect.Rotations.Get(parentE).Radians;

                    VectorUtils.LocalToWorld(
                        parentPosition, parentRotation,
                        position, rotation,
                        out position, out rotation);
                }
            }

            if (_prefabReferenceAspect.Prefabs.Has(prefab))
            {
                UnityEngine.Transform prefabTr = _prefabReferenceAspect.Prefabs.Get(prefab).Prefab.transform;
                UnityEngine.Transform instanceTr = Instantiate(prefabTr,
                    TransformUtils.PositionToVector3(position),
                    TransformUtils.RotationToQuaternion(rotation));

                instance = _conversion.ConvertGameObjectToEntity(World, instanceTr.GetComponent<GameObjectConverter>());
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
                    UnityEngine.Transform instanceTr = Instantiate(prefabTr,
                        TransformUtils.PositionToVector3(position),
                        TransformUtils.RotationToQuaternion(rotation));

                    instanceTrReference.Transform = instanceTr;
                }
            }

            ref Position positionComp = ref _transformAspect.Positions.Get(instance);
            ref Rotation rotationComp = ref _transformAspect.Rotations.Get(instance);

            positionComp.Value = requestPosition;
            rotationComp.Radians = requestRadians;

            if (requestParent.HasValue)
            {
                ref Parent parent = ref _transformAspect.Parents.Add(instance);
                parent.Value = requestParent.Value;
            }

            return instance;
        }

        private ProtoEntity InstantiateWithoutSetTransform(in ProtoEntity eRequest)
        {
            ProtoEntity prefab = _prefabAspect.GetPrefabFromRequest(eRequest);
            ProtoEntity instance;

            // Это внешний префаб, создаём новую сущность
            if (_prefabReferenceAspect.Prefabs.Has(prefab))
            {
                UnityEngine.Transform prefabTr = _prefabReferenceAspect.Prefabs.Get(prefab).Prefab.transform;
                UnityEngine.Transform instanceTr = Instantiate(prefabTr);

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

            return instance;
        }

        private UnityEngine.Transform Instantiate(UnityEngine.Transform prefab)
        {
            return Object.Instantiate(prefab);
        }

        private UnityEngine.Transform Instantiate(UnityEngine.Transform prefab, Vector3 position, Quaternion rotation)
        {
            return Object.Instantiate(prefab, position, rotation, new InstantiateParameters { worldSpace = true });
        }
    }
}