using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Portal
{
    public class PortalSystem : SystemBase
    {
        private PortalAspect _portalAspect;
        private TransformAspect _transformAspect;

        private ProtoIt _portalIt;
        private ProtoIt _transformsIt;

        protected override void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _portalAspect = world.Aspect<PortalAspect>();
            _transformAspect = world.Aspect<TransformAspect>();

            _portalIt = new ProtoIt(new[] { typeof(PortalBoundsAABB) });
            _portalIt.Init(world);

            _transformsIt = new ProtoIt(new[] { typeof(Position), typeof(TeleportableTag) });
            _transformsIt.Init(world);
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

                    if (position.X < bounds.CenterX - bounds.ExtendsX)
                    {
                        position.X += sizeX;
                    }
                    else if (position.X > bounds.CenterX + bounds.ExtendsX)
                    {
                        position.X -= sizeX;
                    }

                    if (position.Y < bounds.CenterY - bounds.ExtendsY)
                    {
                        position.Y += sizeY;
                    }
                    else if (position.Y > bounds.CenterY + bounds.ExtendsY)
                    {
                        position.Y -= sizeY;
                    }
                }
            }
        }
    }
}