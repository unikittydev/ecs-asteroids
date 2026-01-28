using Leopotam.EcsProto;

namespace Asteroids.Transform.Unity
{
    /// <summary>
    /// Аспект Transform'а со ссылками на монобехи.
    /// </summary>
    public class TransformWithReferenceAspect : AspectBase
    {
        [CreateAspect] private TransformAspect _aspect;

        [CreatePool] private ProtoPool<TransformReference> _transforms;
        [CreatePool] private ProtoPool<DebugTransformReference> _debugTransforms;

        public ProtoPool<TransformReference> Transforms => _transforms;
        public ProtoPool<DebugTransformReference> DebugTransforms => _debugTransforms;
        public ProtoPool<Position> Positions => _aspect.Positions;
        public ProtoPool<Rotation> Rotations => _aspect.Rotations;
        public ProtoPool<Parent> Parents => _aspect.Parents;
    }
}
