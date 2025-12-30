using Leopotam.EcsProto;

namespace Asteroids.Prefabs.Unity
{
    public class PrefabReferenceAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PrefabReference> Prefabs;
    }
}