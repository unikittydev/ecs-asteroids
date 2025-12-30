using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Portal
{
    public class PortalSystem : SystemBase
    {
        private PortalAspect _portalAspect;
        private TransformAspect _transformAspect;

        private IProtoIt _portalIt;
        private IProtoIt _transformsIt;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _portalAspect = world.Aspect<PortalAspect>();
            _transformAspect = world.Aspect<TransformAspect>();

            _portalIt = world
                .Iterator()
                .Include<PortalBoundsAABB>()
                .Create();

            _transformsIt = world
                .Iterator()
                .Include<Position, TeleportableTag>()
                .Create();
        }

        protected override void Run()
        {
            foreach (ProtoEntity ePortal in _portalIt)
            {
                ref PortalBoundsAABB bounds = ref _portalAspect.Portals.Get(ePortal);

                float sizeX = bounds.ExtendsX * 2f;
                float sizeY = bounds.ExtendsY * 2f;

                foreach (ProtoEntity eTr in _transformsIt)
                {
                    ref Position position = ref _transformAspect.Positions.Get(eTr);

                    if (position.Value.X < bounds.CenterX - bounds.ExtendsX)
                    {
                        position.Value.X += sizeX;
                    }
                    else if (position.Value.X > bounds.CenterX + bounds.ExtendsX)
                    {
                        position.Value.X -= sizeX;
                    }

                    if (position.Value.Y < bounds.CenterY - bounds.ExtendsY)
                    {
                        position.Value.Y += sizeY;
                    }
                    else if (position.Value.Y > bounds.CenterY + bounds.ExtendsY)
                    {
                        position.Value.Y -= sizeY;
                    }
                }
            }
        }
    }
}