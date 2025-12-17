using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Transform.Unity
{
    public class TransformSystem : IProtoInitSystem, IProtoRunSystem
    {
        private const float DEFAULT_DEPTH = 0f;

        private TransformWithReferenceAspect _aspect;
        private ProtoIt _it;

        public void Init(IProtoSystems systems)
        {
            _aspect = systems.World().Aspect<TransformWithReferenceAspect>();
            _it = new ProtoIt(new[] { typeof(Position), typeof(Rotation), typeof(TransformReference) });
            _it.Init(systems.World());
        }

        public void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                ref Position position = ref _aspect.Positions.Get(e);
                ref Rotation rotation = ref _aspect.Rotations.Get(e);
                ref TransformReference tr = ref _aspect.Transforms.Get(e);

                tr.Transform.SetPositionAndRotation(new Vector3(position.X, position.Y, DEFAULT_DEPTH), Quaternion.AngleAxis(rotation.Radians * Mathf.Rad2Deg, Vector3.forward));
            }
        }
    }
}
