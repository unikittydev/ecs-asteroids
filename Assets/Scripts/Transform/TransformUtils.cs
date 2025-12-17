using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Transform
{
    public static class TransformExtensions
    {
        public static ProtoEntity Instantiate(this ProtoWorld world, ProtoEntity prefab)
        {
            ProtoEntity e = world.CloneEntity(prefab);

            ProtoPool<HasReferenceToUnityObjectTag> referencesPool = world.Pool<HasReferenceToUnityObjectTag>();

            if (referencesPool.Has(e))
            {
                world.AddComponents(e, (ProtoEntity _, ref NeedsToCloneUnityObject cloneInfo) =>
                {
                    cloneInfo.Source = prefab;
                });
            }
            return e;
        }
    }
}
