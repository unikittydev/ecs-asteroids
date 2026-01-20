using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Transform.Unity
{
    public class TransformSystem : SystemBase
    {
        [GetAspect] private TransformWithReferenceAspect _aspect;

        private IProtoIt _it = ProtoIterator
            .Include<Position, Rotation, TransformReference>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                ref Position position = ref _aspect.Positions.Get(e);
                ref Rotation rotation = ref _aspect.Rotations.Get(e);
                ref TransformReference tr = ref _aspect.Transforms.Get(e);

                // rotation.Radians: [0, 2*Pi)
                rotation.Radians = (rotation.Radians + MathUtils.TAU) % MathUtils.TAU;

                Vector2 localPosition = position.Value;
                float localRotation = rotation.Radians;

                // Учитывается только один родитель. В этом случае позиция и вращение интерпретируются как "в пространстве родителя".
                if (_aspect.Parents.Has(e))
                {
                    ProtoEntity parent = _aspect.Parents.Get(e).Value;

                    Vector2 parentPosition = _aspect.Positions.Get(parent).Value;
                    float parentRotation = _aspect.Rotations.Get(parent).Radians;

                    localPosition = parentPosition + VectorUtils.Rotate(localPosition, parentRotation / 2f);
                    localRotation += parentRotation;
                }

                tr.Transform.SetPositionAndRotation(
                    TransformUtils.PositionToVector3(localPosition),
                    TransformUtils.RotationToQuaternion(localRotation));
            }
        }
    }
}
