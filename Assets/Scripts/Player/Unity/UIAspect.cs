using Leopotam.EcsProto;

namespace Asteroids.Player.Unity
{
    public class UIAspect : AspectBase
    {
        [CreatePool]
        public ProtoPool<FormattableTextReference> FormattableText;
        [CreatePool]
        public ProtoPool<ProgressBarReference> ProgressBar;
    }
}
