using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Transform.Unity
{
    public class DebugProtoEventListener : IProtoEventListener
    {
        private readonly TransformWithReferenceAspect _transformAspect;

        public DebugProtoEventListener(ProtoWorld world)
        {
            _transformAspect = world.Aspect<TransformWithReferenceAspect>();
        }

        public void OnEntityCreated(ProtoEntity e)
        {
            UnityEngine.Transform tr = new GameObject($"e:{e.ToString()}").transform;

            ref DebugTransformReference trReference = ref _transformAspect.DebugTransforms.Add(e);
            trReference.Transform = tr;
        }

        public void OnEntityChanged(ProtoEntity entity, ushort poolId, bool added)
        {

        }

        public void OnEntityDestroyed(ProtoEntity entity)
        {
            GameObject go = GameObject.Find($"e:{entity.ToString()}");

            if (go)
            {
                Object.Destroy(go);
            }
        }

        public void OnWorldResized(int capacity)
        {

        }

        public void OnWorldDestroyed()
        {

        }
    }
}