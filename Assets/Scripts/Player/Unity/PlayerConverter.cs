using Asteroids.Conversion.Unity;
using Asteroids.Portal;
using Asteroids.Utils;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Player.Unity
{
    public class PlayerConverter : Converter
    {
        [SerializeField] private float _forwardSpeed;
        [SerializeField] private float _rotationSpeedInDegrees;
        [SerializeField] private float _maxForwardSpeed;
        [SerializeField] private float _maxRotationSpeedInDegrees;

        protected override void Convert(in ProtoWorld world, in ProtoEntity e)
        {
            world.AddComponents(e, (ProtoEntity e, ref PlayerTag _, ref TeleportableTag _, ref PlayerMovementSpeed speed) =>
            {
                speed.ForwardSpeed = _forwardSpeed;
                speed.RotationSpeed = _rotationSpeedInDegrees * Mathf.Deg2Rad;
                speed.MaxForwardSpeed = _maxForwardSpeed;
                speed.MaxRotationSpeed = _maxRotationSpeedInDegrees * Mathf.Deg2Rad;
            });
        }
    }
}