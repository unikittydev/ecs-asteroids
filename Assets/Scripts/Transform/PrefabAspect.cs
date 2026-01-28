using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Prefabs
{
    /// <summary>
    /// Аспект префабов.
    /// </summary>
    public class PrefabAspect : AspectBase
    {
        [CreatePool] private ProtoPool<InstantiatePrefabRequest> InstantiatePrefabRequest;
        [CreatePool] private ProtoPool<SetTransformRequest> SetTransformRequest;

        public void AddInstantiatePrefabRequest(ProtoEntity eRequest, ProtoEntity prefab)
        {
            World.AddComponents(eRequest, (ref InstantiatePrefabRequest request) =>
            {
                request.Prefab = prefab;
            });
        }

        public ProtoEntity GetPrefabFromRequest(ProtoEntity eRequest)
        {
            return InstantiatePrefabRequest.Get(eRequest).Prefab;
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
            return SetTransformRequest.Has(eRequest);
        }

        public (Vector2 position, float radians, ProtoEntity? parent) GetTransformRequestData(ProtoEntity eRequest)
        {
            SetTransformRequest request = SetTransformRequest.Get(eRequest);
            return (request.Position, request.Radians, request.Parent);
        }
    }
}