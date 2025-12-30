using System.Collections.Generic;
using UnityEngine;

namespace Asteroids.Transform.Unity
{
    public class ProtoEntityDebugInfo : MonoBehaviour
    {
        [field: SerializeField]
        public int EntityId { get; set; }

        [SerializeField]
        private List<DebugComponentData> _components = new();

        public List<DebugComponentData> Components => _components;
    }
}