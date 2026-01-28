using System.Collections.Generic;
using UnityEngine;

namespace Asteroids.Transform.Unity
{
    /// <summary>
    /// Компонент для отображения информации о сущности.
    /// </summary>
    public class ProtoEntityDebugInfo : MonoBehaviour
    {
        [field: SerializeField]
        public int EntityId { get; set; }

        [SerializeField]
        private List<DebugComponentData> _components = new();

        public List<DebugComponentData> Components => _components;
    }
}