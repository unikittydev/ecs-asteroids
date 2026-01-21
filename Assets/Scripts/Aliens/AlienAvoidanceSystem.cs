using Asteroids.Objects;
using Asteroids.Player;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Aliens
{
    public class AlienAvoidanceSystem : SystemBase
    {
        [GetAspect] private AlienAspect _alienAspect;
        [GetAspect] private TransformAspect _transformAspect;

        private IProtoIt _it = ProtoIterator
            .Include<AlienTag, AlienMovement, AlienBrain>()
            .Create();

        private IProtoIt _avoidIt = ProtoIterator
            .Include<ObstacleTag, Position>()
            .Create();

        private IProtoIt _chaseIt = ProtoIterator
            .Include<PlayerTag, Position>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity e in _it)
            {
                Position position = _transformAspect.Positions.Get(e);
                AlienBrain brain = _alienAspect.AlienBrains.Get(e);
                ref AlienMovement movement = ref _alienAspect.AlienMovements.Get(e);

                Vector2 alienPosition = position.Value;

                // Находим ближайшее препятствие (дельта-вектор от пришельца до препятствия)
                Vector2 closestObstacleDelta = GetClosestObstacleDelta(alienPosition, out ProtoEntity? closestObstacleE);

                bool isAlien = closestObstacleE.HasValue && _alienAspect.AlienTags.Has(closestObstacleE.Value);

                // Собратья-пришельцы тоже считаются препятствиями, но к ним можно подлететь ближе
                Vector2 avoidForce = CalculateAvoidForce(closestObstacleDelta, !isAlien ? brain.Radius : brain.Radius / 2f) * brain.AvoidWeight;

                // Находим ближайшего игрока для преследования
                Vector2? playerPosition = null;
                foreach (ProtoEntity playerE in _chaseIt)
                {
                    playerPosition = _transformAspect.Positions.Get(playerE).Value;
                    break;
                }

                // Вычисляем силу преследования к игроку
                Vector2 chaseForce = Vector2.Zero;
                if (playerPosition.HasValue)
                {
                    chaseForce = CalculateChaseForce(alienPosition, playerPosition.Value) * brain.ChaseWeight;
                }

                // Итоговая желаемая скорость: избегание + захват цели
                Vector2 desiredVelocity = VectorUtils.Normalize(avoidForce + chaseForce) * movement.MaxVelocity;

                // Устанавливаем желаемую скорость для компонента движения
                movement.DesiredVelocity = desiredVelocity;
            }
        }

        /// <summary>
        /// Рассчитывает относительную позицию до ближайшего препятствия
        /// </summary>
        private Vector2 GetClosestObstacleDelta(in Vector2 position, out ProtoEntity? closestObstacleE)
        {
            Vector2? closest = null;
            float minSqrDist = float.MaxValue;

            foreach (ProtoEntity obstacleE in _avoidIt)
            {
                Vector2 obstaclePos = _transformAspect.Positions.Get(obstacleE).Value;
                float sqrDist = VectorUtils.SqrMagnitude(obstaclePos - position);

                if (sqrDist < minSqrDist)
                {
                    minSqrDist = sqrDist;
                    closest = obstaclePos;
                    closestObstacleE = obstacleE;
                }
            }

            closestObstacleE = null;
            return closest.HasValue ? closest.Value - position : Vector2.Zero;
        }

        /// <summary>
        /// Метод вычисляет силу преследования (chase force) к игроку
        /// </summary>
        private Vector2 CalculateChaseForce(in Vector2 alienPosition, in Vector2 playerPosition)
        {
            // Нормализованное направление к игроку
            return VectorUtils.Normalize(playerPosition - alienPosition);
        }

        /// <summary>
        /// closestObstacleDelta — это вектор от позиции пришельца до ближайшего препятствия (например, астероида)
        /// Метод вычисляет силу избегания (avoid force) ближайшего препятствия
        /// </summary>
        private Vector2 CalculateAvoidForce(in Vector2 closestObstacleDelta, float avoidRadius)
        {
            // Расстояние в квадрате до препятствия
            float obstacleSqrDist = VectorUtils.SqrMagnitude(closestObstacleDelta);
            float avoidRadiusSqr = avoidRadius * avoidRadius;
            if (obstacleSqrDist < avoidRadiusSqr && obstacleSqrDist > 0f)
            {
                // Направление избегания — в противоположную сторону от препятствия
                Vector2 away = VectorUtils.Normalize(-closestObstacleDelta);
                // Чем ближе к препятствию, тем сильнее воздействие
                float strength = 1f - (obstacleSqrDist / avoidRadiusSqr);
                return away * strength;
            }
            // Нет необходимости избегать
            return Vector2.Zero;
        }
    }
}