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
                ref Position positionComp = ref _aspect.Positions.Get(e);
                ref Rotation rotationComp = ref _aspect.Rotations.Get(e);
                ref TransformReference tr = ref _aspect.Transforms.Get(e);

                // rotation.Radians: [0, 2*Pi)
                rotationComp.Radians = (rotationComp.Radians + MathUtils.TAU) % MathUtils.TAU;

                Vector2 position = positionComp.Value;
                float rotation = rotationComp.Radians;

                // Учитывается только один родитель. В этом случае позиция и вращение интерпретируются как "в пространстве родителя".
                if (_aspect.Parents.Has(e))
                {
                    ProtoEntity parent = _aspect.Parents.Get(e).Value;

                    Vector2 parentPosition = _aspect.Positions.Get(parent).Value;
                    float parentRotation = _aspect.Rotations.Get(parent).Radians;

                    VectorUtils.LocalToWorld(
                        parentPosition, parentRotation,
                        position, rotation,
                        out position, out rotation);
                }

                tr.Transform.SetPositionAndRotation(
                    TransformUtils.PositionToVector3(position),
                    TransformUtils.RotationToQuaternion(rotation));
            }
        }
    }
}
