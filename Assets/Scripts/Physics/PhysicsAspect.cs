using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    /// <summary>
    /// Аспект физических компонентов.
    /// </summary>
    public class PhysicsAspect : AspectBase
    {
        [CreatePool] public ProtoPool<PhysicsBody> Bodies;
        [CreatePool] public ProtoPool<CircleCollider> Colliders;
        [CreatePool] public ProtoPool<BoxTrigger> Triggers;
        [CreatePool] public ProtoPool<Velocity> Velocities;
        [CreatePool] public ProtoPool<Torque> Torques;
        [CreatePool] private ProtoPool<SetVelocitiesRequest> SetVelocitiesRequests;

        /// <summary>
        /// Добавить запрос на установку скоростей при создании префаба.
        /// </summary>
        public void AddSetVelocitiesRequest(ProtoEntity eRequest, Vector2 velocity, float torque)
        {
            World.AddComponents(eRequest, (ref SetVelocitiesRequest request) =>
            {
                request.InitialVelocity = velocity;
                request.InitialTorque = torque;
            });
        }

        /// <summary>
        /// Есть ли запрос на установку скоростей?
        /// </summary>
        public bool HasSetVelocitiesRequest(ProtoEntity eRequest)
        {
            return SetVelocitiesRequests.Has(eRequest);
        }

        /// <summary>
        /// Получить данные о запросе на установку скоростей.
        /// </summary>
        public (Vector2 initialVelocity, float initialTorque) GetVelocitiesRequestData(ProtoEntity eRequest)
        {
            SetVelocitiesRequest request = SetVelocitiesRequests.Get(eRequest);
            return (request.InitialVelocity, request.InitialTorque);
        }
    }
}