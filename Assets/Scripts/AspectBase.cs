using System;
using System.Linq;
using System.Reflection;
using Leopotam.EcsProto;

namespace Asteroids
{
    public static class ReflectionUtils
    {
        public static FieldInfo[] GetFields<TField>(object @object)
        {
            return @object.GetType()
                .GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                .Where(fi => (typeof(TField) == fi.FieldType || typeof(TField).IsAssignableFrom(fi.FieldType)))
                .ToArray();
        }

        public static FieldInfo[] GetFieldsWithAttribute<TField, TAttribute>(object @object)
            where TAttribute : Attribute
        {
            return @object.GetType()
                .GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                .Where(fi =>
                    fi.GetCustomAttributes<TAttribute>().Any()
                    && (typeof(TField) == fi.FieldType || typeof(TField).IsAssignableFrom(fi.FieldType)))
                .ToArray();
        }
    }

    public abstract class AspectBase : IProtoAspect
    {
        private ProtoWorld _world;

        void IProtoAspect.Init(ProtoWorld world)
        {
            _world = world;
            _world.AddAspect(this);

            InitPools();
            InitChildAspects();

            Init();
        }

        void IProtoAspect.PostInit()
        {
            PostInitIterators();
            PostInitChildAspects();

            PostInit();
        }

        ProtoWorld IProtoAspect.World()
        {
            return _world;
        }

        private void InitPools()
        {
            FieldInfo[] pools = ReflectionUtils.GetFieldsWithAttribute<IProtoPool, CreatePoolAttribute>(this);

            foreach (FieldInfo fi in pools)
            {
                IProtoPool pool = (IProtoPool)Activator.CreateInstance(fi.FieldType);
                fi.SetValue(this, pool);
                _world.AddPool(pool);
            }
        }

        private void PostInitIterators()
        {
            FieldInfo[] its = ReflectionUtils.GetFields<IProtoIt>(this);

            foreach (IProtoIt it in its.Select(fi => (IProtoIt)fi.GetValue(this)))
            {
                it.Init(_world);
            }
        }

        private void InitChildAspects()
        {
            FieldInfo[] createAspects = ReflectionUtils.GetFieldsWithAttribute<IProtoAspect, CreateAspectAttribute>(this);
            FieldInfo[] getAspects = ReflectionUtils.GetFieldsWithAttribute<IProtoAspect, GetAspectAttribute>(this);

            foreach (FieldInfo fi in createAspects)
            {
                IProtoAspect aspect = (IProtoAspect)Activator.CreateInstance(fi.FieldType);
                fi.SetValue(this, aspect);
                aspect.Init(_world);
            }

            foreach (FieldInfo fi in getAspects)
            {
                IProtoAspect aspect = _world.Aspect(fi.FieldType);
                fi.SetValue(this, aspect);
                aspect.Init(_world);
            }
        }

        private void PostInitChildAspects()
        {
            FieldInfo[] aspects = ReflectionUtils.GetFields<IProtoAspect>(this);

            foreach (IProtoAspect aspect in aspects.Select(fi => (IProtoAspect)fi.GetValue(this)))
            {
                aspect.PostInit();
            }
        }

        protected virtual void Init()
        {
        }

        protected virtual void PostInit()
        {
        }
    }
}