using System.Linq;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Transform.Unity
{
    /// <summary>
    /// Слушатель событий мира, нужен для отладки.
    /// </summary>
    public class DebugProtoEventListener : IProtoEventListener
    {
        private readonly ProtoWorld _world;
        private readonly TransformWithReferenceAspect _transformAspect;

        public bool LogEntityEvents { get; set; }

        public DebugProtoEventListener(ProtoWorld world)
        {
            _world = world;
            _transformAspect = _world.Aspect<TransformWithReferenceAspect>();
        }

        public void OnEntityCreated(ProtoEntity entity)
        {
            UnityEngine.Transform tr = new GameObject($"e:{entity.ToString()}").transform;

            ref DebugTransformReference trReference = ref _transformAspect.DebugTransformReference.Add(entity);
            trReference.Transform = tr;

            if (LogEntityEvents)
            {
                Debug.Log($"OnEntityCreated: e:{entity}");
            }
        }

        public void OnEntityChanged(ProtoEntity entity, ushort poolId, bool added)
        {
            IProtoPool pool = _world.Pools().Data().FirstOrDefault(pool => pool.Id() == poolId);

            if (LogEntityEvents)
            {
                Debug.Log($"OnEntityChanged: e:{entity} component:{pool?.GetType().GenericTypeArguments[0].Name}");
            }
        }

        public void OnEntityDestroyed(ProtoEntity entity)
        {
            if (LogEntityEvents)
            {
                Debug.Log($"OnEntityDestroyed: e:{entity}");
            }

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