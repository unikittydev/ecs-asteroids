using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Conversion.Unity
{
    [RequireComponent(typeof(GameObjectConverter))]
    public abstract class Converter : MonoBehaviour
    {
        internal void ConvertInternal(in ProtoWorld world, in ProtoEntity e)
        {
            Convert(world, e);
            Destroy(this);
        }

        protected abstract void Convert(in ProtoWorld world, in ProtoEntity e);
    }
}