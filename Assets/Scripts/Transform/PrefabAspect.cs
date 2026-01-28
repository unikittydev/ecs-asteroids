using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Prefabs
{
    /// <summary>
    /// Аспект префабов.
    /// </summary>
    public class PrefabAspect : AspectBase
    {
        [CreatePool] private ProtoPool<InstantiatePrefabRequest> InstantiateRequests;
        [CreatePool] private ProtoPool<SetTransformRequest> SetTransformRequests;

        public void AddInstantiatePrefabRequest(ProtoEntity eRequest, ProtoEntity prefab)
        {
            World.AddComponents(eRequest, (ref InstantiatePrefabRequest request) =>
            {
                request.Prefab = prefab;
            });
        }

        public ProtoEntity GetPrefabFromRequest(ProtoEntity eRequest)
        {
            return InstantiateRequests.Get(eRequest).Prefab;
        }

        public void AddSetTransformRequest(ProtoEntity eRequest, Vector2 position, float radians, ProtoEntity? parent = null)
        {
            World.AddComponents(eRequest, (ref SetTransformRequest request) =>
            {
                request.Position = position;
                request.Radians = radians;
                request.Parent = parent;
            });
        }

        public bool HasSetTransformRequest(ProtoEntity eRequest)
        {
            return SetTransformRequests.Has(eRequest);
        }

        public (Vector2 position, float radians, ProtoEntity? parent) GetTransformRequestData(ProtoEntity eRequest)
        {
            SetTransformRequest request = SetTransformRequests.Get(eRequest);
            return (request.Position, request.Radians, request.Parent);
        }
    }
}