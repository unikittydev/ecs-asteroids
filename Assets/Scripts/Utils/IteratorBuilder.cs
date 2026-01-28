using System;
using Leopotam.EcsProto;

namespace Asteroids.Utils
{
    /// <summary>
    /// Утилитарный класс для вызова билдера для упрощённого создания итераторов.
    /// </summary>
    public static class ProtoIterator
    {
        public static IteratorBuilder Include<T1>()
        {
            return new IteratorBuilder()
            {
                _includeTypes = new[] { typeof(T1) },
            };
        }

        public static IteratorBuilder Include<T1, T2>()
        {
            return new IteratorBuilder()
            {
                _includeTypes = new[] { typeof(T1), typeof(T2) }

            };
        }

        public static IteratorBuilder Include<T1, T2, T3>()
        {
            return new IteratorBuilder()
            {
                _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3) }
            };
        }

        public static IteratorBuilder Include<T1, T2, T3, T4>()
        {
            return new IteratorBuilder()
            {
                _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4) }
            };
        }

        public static IteratorBuilder Include<T1, T2, T3, T4, T5>()
        {
            return new IteratorBuilder()
            {
                _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5) }
            };
        }

        public static IteratorBuilder Include<T1, T2, T3, T4, T5, T6>()
        {
            return new IteratorBuilder()
            {
                _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6) }
            };
        }

        public static IteratorBuilder Include<T1, T2, T3, T4, T5, T6, T7>()
        {
            return new IteratorBuilder()
            {
                _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7) }
            };
        }

        public static IteratorBuilder Include<T1, T2, T3, T4, T5, T6, T7, T8>()
        {
            return new IteratorBuilder()
            {
                _includeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8) }
            };
        }

        public static IteratorBuilder Exclude<T1>()
        {
            return new IteratorBuilder()
            {
                _excludeTypes = new[] { typeof(T1) }
            };
        }

        public static IteratorBuilder Exclude<T1, T2>()
        {
            return new IteratorBuilder()
            {
                _excludeTypes = new[] { typeof(T1), typeof(T2) }
            };
        }

        public static IteratorBuilder Exclude<T1, T2, T3>()
        {
            return new IteratorBuilder()
            {
                _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3) }
            };
        }

        public static IteratorBuilder Exclude<T1, T2, T3, T4>()
        {
            return new IteratorBuilder()
            {
                _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4) }
            };
        }

        public static IteratorBuilder Exclude<T1, T2, T3, T4, T5>()
        {
            return new IteratorBuilder()
            {
                _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5) }
            };
        }

        public static IteratorBuilder Exclude<T1, T2, T3, T4, T5, T6>()
        {
            return new IteratorBuilder()
            {
                _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6) }
            };
        }

        public static IteratorBuilder Exclude<T1, T2, T3, T4, T5, T6, T7>()
        {
            return new IteratorBuilder()
            {
                _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7) }
            };
        }

        public static IteratorBuilder Exclude<T1, T2, T3, T4, T5, T6, T7, T8>()
        {
            return new IteratorBuilder()
            {
                _excludeTypes = new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5), typeof(T6), typeof(T7), typeof(T8) }
            };
        }
    }

    public class IteratorBuilder
    {
        internal Type[] _includeTypes;
        internal Type[] _excludeTypes;

        internal IteratorBuilder() { }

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

            return it;
        }
    }
}