using Asteroids.Transform.Unity;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Boot
{
    /// <summary>
    /// Точка входа в игру.
    /// </summary>
    public class EntryPoint : MonoBehaviour
    {
        private ProtoWorld _world;

        private DebugProtoEventListener _debugEventListener;
        private SystemsRunner _systemsRunner;

        [SerializeField] private bool _logEntityEvents;

        private void Awake()
        {
            InitializeWorld();
            InitializeEventListeners();
            InitializeSystemsRunner();
        }

        private void InitializeWorld()
        {
            _world = new ProtoWorld(new RootAspect());
        }

        private void InitializeEventListeners()
        {
            _debugEventListener = new DebugProtoEventListener(_world);
            _world.AddEventListener(_debugEventListener);

            _debugEventListener.LogEntityEvents = _logEntityEvents;
        }

        private void InitializeSystemsRunner()
        {
            _systemsRunner = new SystemsRunner(_world);
            _systemsRunner.InitInitializationGroup();
            _systemsRunner.InitUpdateGroup();
            _systemsRunner.InitFixedUpdateGroup();
        }

        private void Start()
        {
            _systemsRunner.RunInitializationSystems();
        }

        private void OnDestroy()
        {
            _systemsRunner.Destroy();
            _world?.Destroy();
            _world = null;
        }

        private void OnValidate()
        {
            if (_debugEventListener != null)
            {
                _debugEventListener.LogEntityEvents = _logEntityEvents;
            }
        }
    }
}
