using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Transform.Unity
{
    public class CloneUnityObjectSystem : SystemBase
    {
        private TransformWithReferenceAspect _transformAspect;
        private CloneUnityObjectAspect _cloneAspect;

        private ProtoIt _it;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _transformAspect = world.Aspect<TransformWithReferenceAspect>();
            _cloneAspect = world.Aspect<CloneUnityObjectAspect>();

            _it = new ProtoIt(new[] { typeof(NeedsToCloneUnityObject) });
            _it.Init(world);
        }

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                ProtoEntity source = _cloneAspect.CloneInfo.Get(e).Source;

                ref TransformReference sourceTransform = ref _transformAspect.Transforms.Get(source);
                ref TransformReference targetTransform = ref _transformAspect.Transforms.Get(e);

                UnityEngine.Transform prefab = sourceTransform.Transform;
                UnityEngine.Transform instance = Object.Instantiate(prefab, prefab.position, prefab.rotation, prefab.parent);
                targetTransform.Transform = instance;

                _cloneAspect.CloneInfo.Del(e);
            }
        }
    }
}