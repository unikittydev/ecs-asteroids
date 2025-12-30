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

                tr.Transform.SetPositionAndRotation(
                    TransformUtils.PositionToVector3(position.Value),
                    TransformUtils.RotationToQuaternion(rotation.Radians));
            }
        }
    }
}
