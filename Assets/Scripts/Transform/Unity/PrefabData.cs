using System;
using Leopotam.EcsProto;
using UnityEngine;

namespace Asteroids.Conversion.Unity
{
    public struct PrefabData
    {
        public GameObject Prefab;
        public Action<ProtoEntity> OnPrefabConverted;
    }
}