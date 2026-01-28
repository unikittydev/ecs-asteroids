using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Transform.Unity
{
    /// <summary>
    /// Система позиционирования сущностей.
    /// Поддерживает только 0 или 1 родителя (вложенность родителей запрещена).
    /// Позиция и вращения интерпретирует относительно родителя, если он есть, иначе относительно начала координат.
    /// Здесь же включается или выключается объект на сцене при наличии нужного тэга.
    /// </summary>
    public class TransformSystem : SystemBase
    {
        [GetAspect] private TransformWithReferenceAspect _transformAspect;
        [GetAspect] private EntityAspect _entityAspect;

        private IProtoIt _it = ProtoIterator
            .Include<Position, Rotation, TransformReference>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                ref Position positionComp = ref _transformAspect.Position.Get(e);
                ref Rotation rotationComp = ref _transformAspect.Rotation.Get(e);
                ref TransformReference tr = ref _transformAspect.TransformReference.Get(e);

                // rotation.Radians: [0, 2*Pi)
                rotationComp.Radians = (rotationComp.Radians + MathUtils.TAU) % MathUtils.TAU;

                Vector2 position = positionComp.Value;
                float rotation = rotationComp.Radians;

                // Учитывается только один родитель. В этом случае позиция и вращение интерпретируются как "в пространстве родителя".
                if (_transformAspect.Parent.Has(e))
                {
                    ProtoEntity parent = _transformAspect.Parent.Get(e).Value;

                    Vector2 parentPosition = _transformAspect.Position.Get(parent).Value;
                    float parentRotation = _transformAspect.Rotation.Get(parent).Radians;

                    VectorUtils.LocalToWorld(
                        parentPosition, parentRotation,
                        position, rotation,
                        out position, out rotation);
                }

                tr.Transform.SetPositionAndRotation(
                    TransformUtils.PositionToVector3(position),
                    TransformUtils.RotationToQuaternion(rotation));

                bool isEntityEnabled = !_entityAspect.DisabledTag.Has(e);
                bool isGameObjectEnabled = tr.Transform.gameObject.activeSelf;

                if (isEntityEnabled != isGameObjectEnabled)
                {
                    tr.Transform.gameObject.SetActive(isEntityEnabled);
                }
            }
        }
    }
}
