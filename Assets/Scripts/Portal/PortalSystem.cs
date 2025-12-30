using Asteroids.Transform;
using Asteroids.Utils;
using Leopotam.EcsProto;

namespace Asteroids.Portal
{
    public class PortalSystem : SystemBase
    {
        [GetAspect] private PortalAspect _portalAspect;
        [GetAspect] private TransformAspect _transformAspect;

        private IProtoIt _portalIt = ProtoIterator
            .Include<PortalBoundsAABB>()
            .Create();
        private IProtoIt _transformsIt = ProtoIterator
            .Include<Position, TeleportableTag>()
            .Create();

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