using System;
using System.Collections.Generic;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public class PhysicsCollisionSystem : SystemBase
    {
        private readonly HashSet<(ProtoEntity, ProtoEntity)> _processedPairs = new();

        private ProtoWorld _world;

        private TransformAspect _transformAspect;
        private PhysicsBodyAspect _physicsBodiesAspect;
        private CollisionAspect _collisionAspect;

        private IProtoIt _it1;
        private IProtoIt _it2;
        private IProtoIt _collisionIt;

        protected override void Init(IProtoSystems systems)
        {
            _world = systems.World();

            _transformAspect = _world.Aspect<TransformAspect>();
            _physicsBodiesAspect = _world.Aspect<PhysicsBodyAspect>();
            _collisionAspect = _world.Aspect<CollisionAspect>();

            _it1 = _world
                .Iterator()
                .Include<Position, Velocity, Torque, PhysicsBody>()
                .Create();

            _it2 = _world
                .Iterator()
                .Include<Position, Velocity, Torque, PhysicsBody>()
                .Create();

            _collisionIt = _world
                .Iterator()
                .Include<HandleCollisionEventsRequest>()
                .Create();
        }

        protected override void Run()
        {
            _processedPairs.Clear();

            foreach (ProtoEntity e1 in _it1)
            {
                ref Position position1 = ref _transformAspect.Positions.Get(e1);
                ref Velocity velocity1 = ref _physicsBodiesAspect.Velocities.Get(e1);
                ref Torque torque1 = ref _physicsBodiesAspect.Torques.Get(e1);
                ref PhysicsBody body1 = ref _physicsBodiesAspect.Bodies.Get(e1);

                foreach (ProtoEntity e2 in _it2)
                {
                    if (e1 == e2 || _processedPairs.Contains((e1, e2)) || _processedPairs.Contains((e2, e1)))
                    {
                        continue;
                    }

                    _processedPairs.Add((e1, e2));

                    ref Position position2 = ref _transformAspect.Positions.Get(e2);
                    ref Velocity velocity2 = ref _physicsBodiesAspect.Velocities.Get(e2);
                    ref Torque torque2 = ref _physicsBodiesAspect.Torques.Get(e2);
                    ref PhysicsBody body2 = ref _physicsBodiesAspect.Bodies.Get(e2);

                    bool hasCollision = ResolveCollision(
                        ref position1, ref velocity1, ref torque1, ref body1,
                        ref position2, ref velocity2, ref torque2, ref body2);

                    HandleCollisionEvents(e1, e2, hasCollision);
                }
            }
        }

        /// <summary>
        /// CollisionBegin added on frame collision began, deleted on the next frame.
        /// CollisionStay added on frame collision began, deleted only when collision has ended.
        /// CollisionEnd added on frame collision is completed, deleted on the next frame.
        /// </summary>
        private void HandleCollisionEvents(ProtoEntity e1, ProtoEntity e2, bool hasCollision)
        {
            if (hasCollision)
            {
                bool pairFound = false;
                foreach (ProtoEntity requestEntity in _collisionIt)
                {
                    HandleCollisionEventsRequest req = _collisionAspect.HandleCollisionsRequest.Get(requestEntity);
                    if (req.First == e1 && req.Second == e2 || req.First == e2 && req.Second == e1)
                    {
                        pairFound = true;
                        break;
                    }
                }
                if (!pairFound)
                {
                    _world.NewEntityWithComponents((ProtoEntity _, ref HandleCollisionEventsRequest req) =>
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
                    HandleCollisionEventsRequest req = _collisionAspect.HandleCollisionsRequest.Get(requestEntity);
                    if (req.First == e1 && req.Second == e2 || req.First == e2 && req.Second == e1)
                    {
                        _collisionAspect.HandleCollisionsRequest.Del(requestEntity);
                    }
                }
            }
        }

        private bool ResolveCollision(
            ref Position pos1, ref Velocity vel1, ref Torque torque1, ref PhysicsBody body1,
            ref Position pos2, ref Velocity vel2, ref Torque torque2, ref PhysicsBody body2)
        {
            // Calculate distance between centers
            Vector2 delta = pos2.Value - pos1.Value;

            float distanceSquared = VectorUtils.SqrDistance(pos1.Value, pos2.Value);
            float minDistance = body1.Radius + body2.Radius;
            float minDistanceSquared = minDistance * minDistance;

            // Check if circles are colliding
            if (distanceSquared > minDistanceSquared)
                return false;

            // Handle collision
            const float MIN_DISTANCE = 1e-4f;
            float distance = MathF.Sqrt(distanceSquared);
            distance = MathF.Max(distance, MIN_DISTANCE);

            // Normalize collision normal (from body1 to body2)
            Vector2 n = delta / distance;

            // Calculate contact points relative to centers
            // For spheres, contact point is along the line connecting centers
            // Contact point from center of body1
            Vector2 contact1 = body1.Radius * n;

            // Contact point from center of body2 (opposite direction)
            Vector2 contact2 = -body2.Radius * n;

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
            float inertia1 = 0.5f * body1.Mass * body1.Radius * body1.Radius;
            float inertia2 = 0.5f * body2.Mass * body2.Radius * body2.Radius;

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
    }
}
