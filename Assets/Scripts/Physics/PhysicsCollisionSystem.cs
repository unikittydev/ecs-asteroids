using System;
using System.Collections.Generic;
using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Physics
{
    public class PhysicsCollisionSystem : SystemBase
    {
        private readonly HashSet<(ProtoEntity, ProtoEntity)> processedPairs = new();

        private TransformAspect _transforms;
        private PhysicsBodyAspect _physicsBodies;

        private ProtoIt _it1;
        private ProtoIt _it2;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _transforms = world.Aspect<TransformAspect>();
            _physicsBodies = world.Aspect<PhysicsBodyAspect>();

            _it1 = new ProtoIt(new[] { typeof(Position), typeof(Velocity), typeof(Torque), typeof(PhysicsBody) });
            _it1.Init(world);
            _it2 = new ProtoIt(new[] { typeof(Position), typeof(Velocity), typeof(Torque), typeof(PhysicsBody) });
            _it2.Init(world);
        }

        protected override void Run()
        {
            processedPairs.Clear();

            foreach (ProtoEntity e1 in _it1)
            {
                ref Position position1 = ref _transforms.Positions.Get(e1);
                ref Velocity velocity1 = ref _physicsBodies.Velocities.Get(e1);
                ref Torque torque1 = ref _physicsBodies.Torques.Get(e1);
                ref PhysicsBody body1 = ref _physicsBodies.Bodies.Get(e1);

                foreach (ProtoEntity e2 in _it2)
                {
                    if (e1 == e2 || processedPairs.Contains((e1, e2)) || processedPairs.Contains((e2, e1)))
                    {
                        continue;
                    }

                    processedPairs.Add((e1, e2));

                    ref Position position2 = ref _transforms.Positions.Get(e2);
                    ref Velocity velocity2 = ref _physicsBodies.Velocities.Get(e2);
                    ref Torque torque2 = ref _physicsBodies.Torques.Get(e2);
                    ref PhysicsBody body2 = ref _physicsBodies.Bodies.Get(e2);

                    ResolveCollision(
                        ref position1, ref velocity1, ref torque1, ref body1,
                        ref position2, ref velocity2, ref torque2, ref body2);
                }
            }
        }

        private void ResolveCollision(
            ref Position pos1, ref Velocity vel1, ref Torque torque1, ref PhysicsBody body1,
            ref Position pos2, ref Velocity vel2, ref Torque torque2, ref PhysicsBody body2)
        {
            // Calculate distance between centers
            float dx = pos2.X - pos1.X;
            float dy = pos2.Y - pos1.Y;

            float distanceSquared = dx * dx + dy * dy;
            float minDistance = body1.Radius + body2.Radius;
            float minDistanceSquared = minDistance * minDistance;

            // Check if circles are colliding
            if (distanceSquared > minDistanceSquared)
                return;

            // Handle collision
            float distance = MathF.Sqrt(distanceSquared);

            // Normalize collision normal (from body1 to body2)
            float nx = dx / distance;
            float ny = dy / distance;

            // Calculate contact points relative to centers
            // For spheres, contact point is along the line connecting centers
            // Contact point from center of body1
            float contactX1 = body1.Radius * nx;
            float contactY1 = body1.Radius * ny;

            // Contact point from center of body2 (opposite direction)
            float contactX2 = -body2.Radius * nx;
            float contactY2 = -body2.Radius * ny;

            // Calculate velocity at contact points (linear + rotational)
            // For a rotating circle: v_contact = v_center + ω × r
            // In 2D: v_contact_x = v_center_x - ω * r_y
            //        v_contact_y = v_center_y + ω * r_x

            float omega1 = torque1.RadiansPerSecond; // Angular velocity in radians per second
            float omega2 = torque2.RadiansPerSecond;

            // Velocity at contact point for body1
            float contactVelX1 = vel1.X - omega1 * contactY1;
            float contactVelY1 = vel1.Y + omega1 * contactX1;

            // Velocity at contact point for body2
            float contactVelX2 = vel2.X - omega2 * contactY2;
            float contactVelY2 = vel2.Y + omega2 * contactX2;

            // Relative velocity at contact point
            float relContactVelX = contactVelX2 - contactVelX1;
            float relContactVelY = contactVelY2 - contactVelY1;

            // Calculate relative velocity along normal at contact point
            float velAlongNormal = relContactVelX * nx + relContactVelY * ny;

            // Do not resolve if velocities are separating
            if (velAlongNormal > 0f)
                return;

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
            float rnCross1 = contactX1 * ny - contactY1 * nx;
            float rnCross2 = contactX2 * ny - contactY2 * nx;

            // Calculate denominator for impulse: 1/m1 + 1/m2 + (r1×n)²/I1 + (r2×n)²/I2
            float denominator = (1f / body1.Mass) + (1f / body2.Mass) +
                                (rnCross1 * rnCross1) / inertia1 +
                                (rnCross2 * rnCross2) / inertia2;

            // Calculate impulse scalar
            float impulseScalar = -(1 + restitution) * velAlongNormal;
            impulseScalar /= denominator;

            // Apply linear impulse
            float impulseX = impulseScalar * nx;
            float impulseY = impulseScalar * ny;

            // Update linear velocities
            vel1.X -= impulseX / body1.Mass;
            vel1.Y -= impulseY / body1.Mass;
            vel2.X += impulseX / body2.Mass;
            vel2.Y += impulseY / body2.Mass;

            // Update angular velocities (torques)
            // Torque = r × impulse (cross product)
            // In 2D: τ = r_x * impulse_y - r_y * impulse_x

            float torqueImpulse1 = contactX1 * impulseY - contactY1 * impulseX;
            float torqueImpulse2 = contactX2 * impulseY - contactY2 * impulseX;

            torque1.RadiansPerSecond += torqueImpulse1 / inertia1;
            torque2.RadiansPerSecond += torqueImpulse2 / inertia2;

            // Positional correction to prevent sinking
            const float percent = 0.8f;
            const float slop = 0.01f;

            if (distance < minDistance)
            {
                float penetration = minDistance - distance;
                float correction = MathF.Max(penetration - slop, 0.0f) / (1f / body1.Mass + 1f / body2.Mass) * percent;

                float correctionX = correction * nx;
                float correctionY = correction * ny;

                pos1.X -= correctionX / body1.Mass;
                pos1.Y -= correctionY / body1.Mass;
                pos2.X += correctionX / body2.Mass;
                pos2.Y += correctionY / body2.Mass;
            }
        }
    }
}