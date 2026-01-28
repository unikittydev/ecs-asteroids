using Leopotam.EcsProto;

namespace Asteroids.Player.Unity
{
    /// <summary>
    /// Базовый аспект UI-компонентов.
    /// </summary>
    public class UIAspect : AspectBase
    {
        [CreatePool]
        public ProtoPool<FormattableTextReference> FormattableText;
        [CreatePool]
        public ProtoPool<ProgressBarReference> ProgressBar;
    }
}
