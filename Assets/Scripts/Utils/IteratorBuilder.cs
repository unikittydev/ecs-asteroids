using System;
using Leopotam.EcsProto;

namespace Asteroids.Utils
{
    public class IteratorBuilder
    {
        private ProtoWorld _world;

        private Type[] _includeTypes;
        private Type[] _excludeTypes;

        public IteratorBuilder()
        {
            _includeTypes = null;
            _excludeTypes = null;
        }

        internal IteratorBuilder(ProtoWorld world)
        {
            _world = world;
            _includeTypes = null;
            _excludeTypes = null;
        }

        public IteratorBuilder Include<T1>()
        {
            _includeTypes = new[] { typeof(T1) };
            return this;
        }

        public IteratorBuilder Include<T1, T2>()
        {
            _includeTypes = new[] { typeof(T1), typeof(T2) };
            return this;
        }

        public IteratorBuilder Include<T1, T2, T3>()
        {
            _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3) };
            return this;
        }

        public IteratorBuilder Include<T1, T2, T3, T4>()
        {
            _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4) };
            return this;
        }

        public IteratorBuilder Include<T1, T2, T3, T4, T5>()
        {
            _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5) };
            return this;
        }

        public IteratorBuilder Include<T1, T2, T3, T4, T5, T6>()
        {
            _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6) };
            return this;
        }

        public IteratorBuilder Include<T1, T2, T3, T4, T5, T6, T7>()
        {
            _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7) };
            return this;
        }

        public IteratorBuilder Include<T1, T2, T3, T4, T5, T6, T7, T8>()
        {
            _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8) };
            return this;
        }

        public IteratorBuilder Exclude<T1>()
        {
            _excludeTypes = new[] { typeof(T1) };
            return this;
        }

        public IteratorBuilder Exclude<T1, T2>()
        {
            _excludeTypes = new[] { typeof(T1), typeof(T2) };
            return this;
        }

        public IteratorBuilder Exclude<T1, T2, T3>()
        {
            _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3) };
            return this;
        }

        public IteratorBuilder Exclude<T1, T2, T3, T4>()
        {
            _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4) };
            return this;
        }

        public IteratorBuilder Exclude<T1, T2, T3, T4, T5>()
        {
            _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5) };
            return this;
        }

        public IteratorBuilder Exclude<T1, T2, T3, T4, T5, T6>()
        {
            _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6) };
            return this;
        }

        public IteratorBuilder Exclude<T1, T2, T3, T4, T5, T6, T7>()
        {
            _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7) };
            return this;
        }

        public IteratorBuilder Exclude<T1, T2, T3, T4, T5, T6, T7, T8>()
        {
            _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8) };
            return this;
        }

        public IProtoIt Create()
        {
            IProtoIt it;

            if (_excludeTypes != null)
            {
                it = new ProtoItExc(_includeTypes, _excludeTypes);
            }
            else
            {
                it = new ProtoIt(_includeTypes);
            }

            _includeTypes = null;
            _excludeTypes = null;

            it.Init(_world);
            return it;
        }

        public IProtoIt CreateNew()
        {
            IProtoIt it;

            if (_excludeTypes != null)
            {
                it = new ProtoItExc(_includeTypes, _excludeTypes);
            }
            else
            {
                it = new ProtoIt(_includeTypes);
            }

            _includeTypes = null;
            _excludeTypes = null;

            return it;
        }
    }
}