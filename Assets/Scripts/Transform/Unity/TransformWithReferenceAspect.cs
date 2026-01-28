using Leopotam.EcsProto;

namespace Asteroids.Transform.Unity
{
    /// <summary>
    /// Аспект Transform'а со ссылками на монобехи.
    /// </summary>
    public class TransformWithReferenceAspect : AspectBase
    {
        [CreateAspect] private TransformAspect _aspect;

        [CreatePool] private ProtoPool<TransformReference> m_transformReference;
        [CreatePool] private ProtoPool<DebugTransformReference> m_debugTransformReference;

        public ProtoPool<TransformReference> TransformReference => m_transformReference;
        public ProtoPool<DebugTransformReference> DebugTransformReference => m_debugTransformReference;
        public ProtoPool<Position> Position => _aspect.Position;
        public ProtoPool<Rotation> Rotation => _aspect.Rotation;
        public ProtoPool<Parent> Parent => _aspect.Parent;
    }
}
