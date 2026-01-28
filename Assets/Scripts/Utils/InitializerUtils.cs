using System;
using System.Linq;
using System.Reflection;
using Leopotam.EcsProto;

namespace Asteroids.Utils
{
    internal static class InitializerUtils
    {
        internal static void InitPools(object @object, ProtoWorld world)
        {
            FieldInfo[] pools = ReflectionUtils.GetFieldsWithAttribute<IProtoPool, CreatePoolAttribute>(@object);

            foreach (FieldInfo fi in pools)
            {
                IProtoPool pool = (IProtoPool)Activator.CreateInstance(fi.FieldType);
                fi.SetValue(@object, pool);
                world.AddPool(pool);
            }
        }

        internal static void InitIterators(object @object, ProtoWorld world)
        {
            FieldInfo[] its = ReflectionUtils.GetFields<IProtoIt>(@object);

            foreach (IProtoIt it in its.Select(fi => (IProtoIt)fi.GetValue(@object)))
            {
                it?.Init(world);
            }
        }

        internal static void CreateAndInitChildAspects(object @object, ProtoWorld world)
        {
            FieldInfo[] createAspects = ReflectionUtils.GetFieldsWithAttribute<IProtoAspect, CreateAspectAttribute>(@object);

            foreach (FieldInfo fi in createAspects)
            {
                IProtoAspect aspect = (IProtoAspect)Activator.CreateInstance(fi.FieldType);
                fi.SetValue(@object, aspect);
                aspect.Init(world);
            }
        }

        internal static void GetChildAspects(object @object, ProtoWorld world)
        {
            FieldInfo[] getAspects = ReflectionUtils.GetFieldsWithAttribute<IProtoAspect, GetAspectAttribute>(@object);

            foreach (FieldInfo fi in getAspects)
            {
                IProtoAspect aspect = world.Aspect(fi.FieldType);
                fi.SetValue(@object, aspect);
            }
        }

        internal static void PostInitChildAspects(object @object, ProtoWorld world)
        {
            FieldInfo[] aspects = ReflectionUtils.GetFields<IProtoAspect>(@object);

            foreach (IProtoAspect aspect in aspects.Select(fi => (IProtoAspect)fi.GetValue(@object)))
            {
                aspect.PostInit();
            }
        }

    }
}