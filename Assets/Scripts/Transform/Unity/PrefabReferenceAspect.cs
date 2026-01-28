using Leopotam.EcsProto;

namespace Asteroids.Prefabs.Unity
{
    /// <summary>
    /// Аспект ссылок на префаб.
    /// </summary>
    public class PrefabReferenceAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PrefabReference> PrefabReference;
    }
}