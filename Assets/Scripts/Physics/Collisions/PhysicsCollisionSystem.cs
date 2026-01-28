using System;
using System.Collections.Generic;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    /// <summary>
    /// Система столкновений между объектами и пересечения объектов с триггерами.
    /// Она обрабатывает столкновения вида "CircleCollider - CircleCollider" и пересечения вида "CircleCollider - BoxTrigger".
    /// </summary>
    public class PhysicsCollisionSystem : SystemBase
    {
        // Для объектов, находящихся друг в друге, чтобы избежать деления на 0.
        private const float MIN_COLLISION_DISTANCE = 1e-4f;

        [GetAspect] private TransformAspect _transformAspect;
        [GetAspect] private PhysicsAspect _physicsAspect;
        [GetAspect] private CollisionAspect _collisionAspect;

        private IProtoIt _itCircle1 = ProtoIterator
            .Include<Position, Velocity, Torque, PhysicsBody, CircleCollider>()
            .Create();
        private IProtoIt _itCircle2 = ProtoIterator
            .Include<Position, Velocity, Torque, PhysicsBody, CircleCollider>()
            .Create();
        private IProtoIt _itTrigger2 = ProtoIterator
            .Include<Position, Rotation, BoxTrigger>()
            .Create();
        private IProtoIt _collisionIt = ProtoIterator
            .Include<HandleCollisionEventsRequest>()
            .Create();

        private readonly HashSet<(ProtoEntity, ProtoEntity)> _processedPairs = new();

        protected override void Run()
        {
            _processedPairs.Clear();

            foreach (ProtoEntity e1 in _itCircle1)
            {
                ref Position position1 = ref _transformAspect.Position.Get(e1);
                ref Velocity velocity1 = ref _physicsAspect.Velocity.Get(e1);
                ref Torque torque1 = ref _physicsAspect.Torque.Get(e1);
                ref PhysicsBody body1 = ref _physicsAspect.PhysicsBody.Get(e1);
                ref CircleCollider col1 = ref _physicsAspect.CircleCollider.Get(e1);

                // Проверка на коллизию с круглыми объектами.
                foreach (ProtoEntity e2 in _itCircle2)
                {
                    if (e1 == e2 || _processedPairs.Contains((e1, e2)) || _processedPairs.Contains((e2, e1)))
                    {
                        continue;
                    }

                    _processedPairs.Add((e1, e2));

                    ref Position position2 = ref _transformAspect.Position.Get(e2);
                    ref Velocity velocity2 = ref _physicsAspect.Velocity.Get(e2);
                    ref Torque torque2 = ref _physicsAspect.Torque.Get(e2);
                    ref PhysicsBody body2 = ref _physicsAspect.PhysicsBody.Get(e2);
                    ref CircleCollider col2 = ref _physicsAspect.CircleCollider.Get(e2);

                    bool hasCollision = ResolveCircleCircleCollision(
                        ref position1, ref velocity1, ref torque1, ref body1, ref col1,
                        ref position2, ref velocity2, ref torque2, ref body2, ref col2);

                    HandleCollisionEvents(e1, e2, hasCollision);
                }

                // Проверка на коллизию с квадратными триггерами.
                foreach (ProtoEntity e2 in _itTrigger2)
                {
                    ref Position position2 = ref _transformAspect.Position.Get(e2);
                    ref Rotation rotation2 = ref _transformAspect.Rotation.Get(e2);
                    ref BoxTrigger trigger2 = ref _physicsAspect.BoxTrigger.Get(e2);

                    Vector2 localPosition = position2.Value;
                    float localRotation = rotation2.Radians;

                    if (_transformAspect.Parent.Has(e2))
                    {
                        ProtoEntity parent = _transformAspect.Parent.Get(e2).Value;

                        Vector2 parentPosition = _transformAspect.Position.Get(parent).Value;
                        float parentRotation = _transformAspect.Rotation.Get(parent).Radians;

                        localPosition = parentPosition + VectorUtils.Rotate(localPosition, parentRotation / 2f);
                        localRotation += parentRotation;
                    }


                    bool enteredTrigger = ResolveCircleBoxTrigger(
                        position1.Value, col1.Radius,
                        localPosition, localRotation, trigger2, e1, e2);

                    HandleCollisionEvents(e1, e2, enteredTrigger);
                }
            }
        }

        /// <summary>
        /// CollisionBegin добавляется в кадр, когда началась коллизия, удаляется в следующем кадре.
        /// CollisionStay добавляется в кадр, когда началась коллизия, удаляется только когда коллизия закончилась.
        /// CollisionEnd добавляется в кадр, когда коллизия закончилась, удаляется в следующем кадре.
        /// </summary>
        private void HandleCollisionEvents(ProtoEntity e1, ProtoEntity e2, bool hasCollision)
        {
            if (hasCollision)
            {
                bool pairFound = false;
                foreach (ProtoEntity requestEntity in _collisionIt)
                {
                    HandleCollisionEventsRequest req = _collisionAspect.HandleCollisionEventsRequest.Get(requestEntity);
                    if (req.First == e1 && req.Second == e2 || req.First == e2 && req.Second == e1)
                    {
                        pairFound = true;
                        break;
                    }
                }
                if (!pairFound)
                {
                    World.NewEntityWithComponents((ref HandleCollisionEventsRequest req) =>
                    {
                        req.First = e1;
                        req.Second = e2;
                    });
                }
            }
            else
            {
                foreach (ProtoEntity requestEntity in _collisionIt)
                {
                    HandleCollisionEventsRequest req = _collisionAspect.HandleCollisionEventsRequest.Get(requestEntity);
                    if (req.First == e1 && req.Second == e2 || req.First == e2 && req.Second == e1)
                    {
                        _collisionAspect.HandleCollisionEventsRequest.Del(requestEntity);
                    }
                }
            }
        }

        private bool ResolveCircleCircleCollision(
            ref Position pos1, ref Velocity vel1, ref Torque torque1, ref PhysicsBody body1, ref CircleCollider col1,
            ref Position pos2, ref Velocity vel2, ref Torque torque2, ref PhysicsBody body2, ref CircleCollider col2)
        {
            // Calculate distance between centers
            Vector2 delta = pos2.Value - pos1.Value;

            float distanceSquared = VectorUtils.SqrDistance(pos1.Value, pos2.Value);
            float minDistance = col1.Radius + col2.Radius;
            float minDistanceSquared = minDistance * minDistance;

            // Check if circles are colliding
            if (distanceSquared > minDistanceSquared)
                return false;

            // Handle collision
            float distance = MathF.Sqrt(distanceSquared);
            distance = MathF.Max(distance, MIN_COLLISION_DISTANCE);

            // Normalize collision normal (from body1 to body2)
            Vector2 n = delta / distance;

            // Calculate contact points relative to centers
            // For spheres, contact point is along the line connecting centers
            // Contact point from center of body1
            Vector2 contact1 = col1.Radius * n;

            // Contact point from center of body2 (opposite direction)
            Vector2 contact2 = -col2.Radius * n;

            // Calculate velocity at contact points (linear + rotational)
            // For a rotating circle: v_contact = v_center + ω × r
            // In 2D: v_contact_x = v_center_x - ω * r_y
            //        v_contact_y = v_center_y + ω * r_x

            float omega1 = torque1.RadiansPerSecond; // Angular velocity in radians per second
            float omega2 = torque2.RadiansPerSecond;

            // Velocity at contact point for body1
            Vector2 contactVel1 = new Vector2(-omega1 * contact1.Y, omega1 * contact1.X) + vel1.Value;

            // Velocity at contact point for body2
            Vector2 contactVel2 = new Vector2(-omega2 * contact2.Y, omega2 * contact2.X) + vel2.Value;

            // Relative velocity at contact point
            Vector2 relContactVel = contactVel2 - contactVel1;

            // Calculate relative velocity along normal at contact point
            float velAlongNormal = VectorUtils.Dot(relContactVel, n);

            // Do not resolve if velocities are separating
            if (velAlongNormal > 0f)
                return false;

            // Calculate restitution (average bounciness)
            float restitution = MathF.Min(body1.Bounciness, body2.Bounciness);

            // Calculate effective mass at contact point
            // Takes into account both linear and rotational inertia

            // Moment of inertia for a solid sphere/disk: I = (2/5) * m * r² for sphere
            // For a 2D disk (simpler): I = (1/2) * m * r²
            float inertia1 = 0.5f * body1.Mass * col1.Radius * col1.Radius;
            float inertia2 = 0.5f * body2.Mass * col2.Radius * col2.Radius;

            // Calculate cross products for torque effect
            // r × n (cross product in 2D: r_x * n_y - r_y * n_x)
            Vector2 rnCross = new(
                VectorUtils.Cross(contact1, n),
                VectorUtils.Cross(contact2, n));

            // Calculate denominator for impulse: 1/m1 + 1/m2 + (r1×n)²/I1 + (r2×n)²/I2
            float denominator = (1f / body1.Mass) + (1f / body2.Mass) +
                                (rnCross.X * rnCross.X) / inertia1 +
                                (rnCross.Y * rnCross.Y) / inertia2;

            // Calculate impulse scalar
            float impulseScalar = -(1f + restitution) * velAlongNormal;
            impulseScalar /= denominator;

            // Apply linear impulse
            Vector2 impulse = impulseScalar * n;

            // Update linear velocities
            vel1.Value -= impulse / body1.Mass;
            vel2.Value += impulse / body2.Mass;

            // Update angular velocities (torques)
            // Torque = r × impulse (cross product)
            // In 2D: τ = r_x * impulse_y - r_y * impulse_x

            float torqueImpulse1 = VectorUtils.Cross(contact1, impulse);
            float torqueImpulse2 = VectorUtils.Cross(contact2, impulse);

            torque1.RadiansPerSecond += torqueImpulse1 / inertia1;
            torque2.RadiansPerSecond += torqueImpulse2 / inertia2;

            // Positional correction to prevent sinking
            const float percent = 0.8f;
            const float slop = 0.01f;

            if (distance < minDistance)
            {
                float penetration = minDistance - distance;
                float correctionFactor = MathF.Max(penetration - slop, 0.0f) / (1f / body1.Mass + 1f / body2.Mass) * percent;

                Vector2 correction = n * correctionFactor;

                pos1.Value -= correction / body1.Mass;
                pos2.Value += correction / body2.Mass;
            }

            return true;
        }

        private bool ResolveCircleBoxTrigger(
            Vector2 pos1, float radius1,
            Vector2 pos2, float rotation2, in BoxTrigger trigger2, ProtoEntity e1, ProtoEntity e2)
        {
            // Compute box center in world coordinates
            Vector2 boxCenter = VectorUtils.LocalToWorldPosition(pos2, rotation2, trigger2.Offset);
            Vector2 boxExtents = trigger2.Extends;
            float boxRotation = rotation2;

            // Transform circle center into box's local space
            Vector2 circleCenterLocal = VectorUtils.WorldToLocalPosition(boxCenter, boxRotation, pos1);

            // Closest point on box to circle center in box's local space
            float closestX = MathF.Max(-boxExtents.X, MathF.Min(circleCenterLocal.X, boxExtents.X));
            float closestY = MathF.Max(-boxExtents.Y, MathF.Min(circleCenterLocal.Y, boxExtents.Y));
            Vector2 closestPoint = new Vector2(closestX, closestY);

            // Distance from circle center to closest point
            float sqrDistance = VectorUtils.SqrMagnitude(circleCenterLocal - closestPoint);

            // Overlap if distance is less than circle radius squared
            return sqrDistance <= radius1 * radius1;
        }
    }
}
