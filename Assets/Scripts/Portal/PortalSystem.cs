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
            .Include<PortalId, PortalBoundsAABB>()
            .Create();
        private IProtoIt _transformsIt = ProtoIterator
            .Include<Position, Teleportable>()
            .Create();

        protected override void Run()
        {
            foreach (ProtoEntity ePortal in _portalIt)
            {
                PortalId portalId = _portalAspect.PortalIds.Get(ePortal);
                PortalBoundsAABB bounds = _portalAspect.PortalBounds.Get(ePortal);

                float sizeX = bounds.Extents.X * 2f;
                float sizeY = bounds.Extents.Y * 2f;

                foreach (ProtoEntity eTr in _transformsIt)
                {
                    Teleportable teleportable = _portalAspect.Teleportables.Get(eTr);

                    if (portalId.Id != teleportable.PortalId)
                    {
                        continue;
                    }

                    ref Position position = ref _transformAspect.Positions.Get(eTr);

                    if (position.Value.X < bounds.Center.X - bounds.Extents.X)
                    {
                        position.Value.X += sizeX;
                    }
                    else if (position.Value.X > bounds.Center.X + bounds.Extents.X)
                    {
                        position.Value.X -= sizeX;
                    }

                    if (position.Value.Y < bounds.Center.Y - bounds.Extents.Y)
                    {
                        position.Value.Y += sizeY;
                    }
                    else if (position.Value.Y > bounds.Center.Y + bounds.Extents.Y)
                    {
                        position.Value.Y -= sizeY;
                    }
                }
            }
        }
    }
}