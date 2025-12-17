using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Conversion.Unity
{
    public sealed class GameObjectConverter : MonoBehaviour
    {
        internal void ConvertInternal(in ProtoWorld world, in ProtoEntity e)
        {
            world.AddComponents<HasReferenceToUnityObjectTag>(e);
            Destroy(this);
        }
    }
}