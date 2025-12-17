using Leopotam.EcsProto;
using UnityEngine;
using Asteroids.Conversion.Unity;
using Asteroids.Utils;

namespace Asteroids.Transform.Unity
{
    public class TransformConverter : Converter
    {
        protected override void Convert(in ProtoWorld world, in ProtoEntity e)
        {
            world.AddComponents(e, (ProtoEntity e, ref TransformReference transformReference, ref Position position, ref Rotation rotation) =>
            {
                UnityEngine.Transform tr = transform;

                transformReference.Transform = tr;

                Vector3 trPosition = tr.position;
                position.X = trPosition.x;
                position.Y = trPosition.y;

                rotation.Radians = Mathf.Deg2Rad * tr.eulerAngles.z;
            });
        }
    }
}
