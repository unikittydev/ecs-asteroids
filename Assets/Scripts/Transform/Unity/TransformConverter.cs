using Leopotam.EcsProto;
using UnityEngine;
using Asteroids.Conversion.Unity;
using Asteroids.Utils;

namespace Asteroids.Transform.Unity
{
    /// <summary>
    /// Конвертер Transform'а.
    /// </summary>
    public class TransformConverter : Converter
    {
        protected override void Convert(ProtoWorld world, ProtoEntity e)
        {
            world.AddComponents(e, (ref TransformReference transformReference, ref Position position, ref Rotation rotation) =>
            {
                UnityEngine.Transform tr = transform;

                transformReference.Transform = tr;

                position.Value = TransformUtils.Vector3ToPosition(tr.position);
                rotation.Radians = Mathf.Deg2Rad * tr.eulerAngles.z;
            });
        }
    }
}
