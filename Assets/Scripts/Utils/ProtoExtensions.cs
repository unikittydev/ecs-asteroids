using System;
using Leopotam.EcsProto;

namespace Asteroids.Utils
{
    public static class ProtoWorldExtensions
    {
        public static IProtoSystems AddServiceAs<T1>(this IProtoSystems systems, object service)
        {
            return systems.AddService(service, typeof(T1));
        }

        public static T GetService<T>(this IProtoSystems systems)
        {
            return (T)systems.Services()[typeof(T)];
        }

        public static ProtoPool<T> Pool<T>(this ProtoWorld world) where T : struct
        {
            return (ProtoPool<T>)world.Pool(typeof(T));
        }

        public static T Aspect<T>(this ProtoWorld world) where T : IProtoAspect
        {
            return (T)world.Aspect(typeof(T));
        }

        public static ProtoPool<T> CreateAndAddPool<T>(this ProtoWorld world, int capacity = 0) where T : struct
        {
            ProtoPool<T> pool = new();
            world.AddPool(pool);
            return pool;
        }

        public static void NewEntityWithComponents<T1>(this ProtoWorld world, in EntityAccessDelegate<T1> onEntityCreate = null)
            where T1 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            onEntityCreate?.Invoke(e, ref component1);
        }

        public static void NewEntityWithComponents<T1, T2>(this ProtoWorld world, in EntityAccessDelegate<T1, T2> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);

            onEntityCreate?.Invoke(e, ref component1, ref component2);
        }

        public static void NewEntityWithComponents<T1, T2, T3>(this ProtoWorld world, in EntityAccessDelegate<T1, T2, T3> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);

            onEntityCreate?.Invoke(e, ref component1, ref component2, ref component3);
        }

        public static void NewEntityWithComponents<T1, T2, T3, T4>(this ProtoWorld world, in EntityAccessDelegate<T1, T2, T3, T4> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);

            onEntityCreate?.Invoke(e, ref component1, ref component2, ref component3, ref component4);
        }

        public static void NewEntityWithComponents<T1, T2, T3, T4, T5>(this ProtoWorld world, in EntityAccessDelegate<T1, T2, T3, T4, T5> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);

            onEntityCreate?.Invoke(e, ref component1, ref component2, ref component3, ref component4, ref component5);
        }

        public static void NewEntityWithComponents<T1, T2, T3, T4, T5, T6>(this ProtoWorld world, in EntityAccessDelegate<T1, T2, T3, T4, T5, T6> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
            where T6 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();
            ProtoPool<T6> pool6 = world.Pool<T6>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);
            ref T6 component6 = ref pool6.Add(e);

            onEntityCreate?.Invoke(e, ref component1, ref component2, ref component3, ref component4, ref component5, ref component6);
        }

        public static void NewEntityWithComponents<T1, T2, T3, T4, T5, T6, T7>(this ProtoWorld world, in EntityAccessDelegate<T1, T2, T3, T4, T5, T6, T7> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
            where T6 : struct
            where T7 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();
            ProtoPool<T6> pool6 = world.Pool<T6>();
            ProtoPool<T7> pool7 = world.Pool<T7>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);
            ref T6 component6 = ref pool6.Add(e);
            ref T7 component7 = ref pool7.Add(e);

            onEntityCreate?.Invoke(e, ref component1, ref component2, ref component3, ref component4, ref component5, ref component6, ref component7);
        }

        public static void NewEntityWithComponents<T1, T2, T3, T4, T5, T6, T7, T8>(this ProtoWorld world, in EntityAccessDelegate<T1, T2, T3, T4, T5, T6, T7, T8> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
            where T6 : struct
            where T7 : struct
            where T8 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();
            ProtoPool<T6> pool6 = world.Pool<T6>();
            ProtoPool<T7> pool7 = world.Pool<T7>();
            ProtoPool<T8> pool8 = world.Pool<T8>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);
            ref T6 component6 = ref pool6.Add(e);
            ref T7 component7 = ref pool7.Add(e);
            ref T8 component8 = ref pool8.Add(e);

            onEntityCreate?.Invoke(e, ref component1, ref component2, ref component3, ref component4, ref component5, ref component6, ref component7, ref component8);
        }

        public static ProtoEntity NewEntityWithComponents<T1>(this ProtoWorld world, in EntityComponentsAccessDelegate<T1> onEntityCreate = null)
            where T1 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            onEntityCreate?.Invoke(ref component1);

            return e;
        }

        public static ProtoEntity NewEntityWithComponents<T1, T2>(this ProtoWorld world, in EntityComponentsAccessDelegate<T1, T2> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);

            onEntityCreate?.Invoke(ref component1, ref component2);

            return e;
        }

        public static ProtoEntity NewEntityWithComponents<T1, T2, T3>(this ProtoWorld world, in EntityComponentsAccessDelegate<T1, T2, T3> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);

            onEntityCreate?.Invoke(ref component1, ref component2, ref component3);

            return e;
        }

        public static ProtoEntity NewEntityWithComponents<T1, T2, T3, T4>(this ProtoWorld world, in EntityComponentsAccessDelegate<T1, T2, T3, T4> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);

            onEntityCreate?.Invoke(ref component1, ref component2, ref component3, ref component4);

            return e;
        }

        public static ProtoEntity NewEntityWithComponents<T1, T2, T3, T4, T5>(this ProtoWorld world, in EntityComponentsAccessDelegate<T1, T2, T3, T4, T5> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);

            onEntityCreate?.Invoke(ref component1, ref component2, ref component3, ref component4, ref component5);

            return e;
        }

        public static ProtoEntity NewEntityWithComponents<T1, T2, T3, T4, T5, T6>(this ProtoWorld world, in EntityComponentsAccessDelegate<T1, T2, T3, T4, T5, T6> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
            where T6 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();
            ProtoPool<T6> pool6 = world.Pool<T6>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);
            ref T6 component6 = ref pool6.Add(e);

            onEntityCreate?.Invoke(ref component1, ref component2, ref component3, ref component4, ref component5, ref component6);

            return e;
        }

        public static ProtoEntity NewEntityWithComponents<T1, T2, T3, T4, T5, T6, T7>(this ProtoWorld world, in EntityComponentsAccessDelegate<T1, T2, T3, T4, T5, T6, T7> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
            where T6 : struct
            where T7 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();
            ProtoPool<T6> pool6 = world.Pool<T6>();
            ProtoPool<T7> pool7 = world.Pool<T7>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);
            ref T6 component6 = ref pool6.Add(e);
            ref T7 component7 = ref pool7.Add(e);

            onEntityCreate?.Invoke(ref component1, ref component2, ref component3, ref component4, ref component5, ref component6, ref component7);

            return e;
        }

        public static ProtoEntity NewEntityWithComponents<T1, T2, T3, T4, T5, T6, T7, T8>(this ProtoWorld world, in EntityComponentsAccessDelegate<T1, T2, T3, T4, T5, T6, T7, T8> onEntityCreate = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
            where T6 : struct
            where T7 : struct
            where T8 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();
            ProtoPool<T6> pool6 = world.Pool<T6>();
            ProtoPool<T7> pool7 = world.Pool<T7>();
            ProtoPool<T8> pool8 = world.Pool<T8>();

            ref T1 component1 = ref pool1.NewEntity(out ProtoEntity e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);
            ref T6 component6 = ref pool6.Add(e);
            ref T7 component7 = ref pool7.Add(e);
            ref T8 component8 = ref pool8.Add(e);

            onEntityCreate?.Invoke(ref component1, ref component2, ref component3, ref component4, ref component5, ref component6, ref component7, ref component8);

            return e;
        }

        public static void AddComponents<T1>(this ProtoWorld world, in ProtoEntity e, in EntityComponentsAccessDelegate<T1> onAddComponents = null)
            where T1 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();

            ref T1 component1 = ref pool1.Add(e);

            onAddComponents?.Invoke(ref component1);
        }

        public static void AddComponents<T1, T2>(this ProtoWorld world, in ProtoEntity e, in EntityComponentsAccessDelegate<T1, T2> onAddComponents = null)
            where T1 : struct
            where T2 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();

            ref T1 component1 = ref pool1.Add(e);
            ref T2 component2 = ref pool2.Add(e);

            onAddComponents?.Invoke(ref component1, ref component2);
        }

        public static void AddComponents<T1, T2, T3>(this ProtoWorld world, in ProtoEntity e, in EntityComponentsAccessDelegate<T1, T2, T3> onAddComponents = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();

            ref T1 component1 = ref pool1.Add(e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);

            onAddComponents?.Invoke(ref component1, ref component2, ref component3);
        }

        public static void AddComponents<T1, T2, T3, T4>(this ProtoWorld world, in ProtoEntity e, in EntityComponentsAccessDelegate<T1, T2, T3, T4> onAddComponents = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();

            ref T1 component1 = ref pool1.Add(e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);

            onAddComponents?.Invoke(ref component1, ref component2, ref component3, ref component4);
        }

        public static void AddComponents<T1, T2, T3, T4, T5>(this ProtoWorld world, in ProtoEntity e, in EntityComponentsAccessDelegate<T1, T2, T3, T4, T5> onAddComponents = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();

            ref T1 component1 = ref pool1.Add(e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);

            onAddComponents?.Invoke(ref component1, ref component2, ref component3, ref component4, ref component5);
        }

        public static void AddComponents<T1, T2, T3, T4, T5, T6>(this ProtoWorld world, in ProtoEntity e, in EntityComponentsAccessDelegate<T1, T2, T3, T4, T5, T6> onAddComponents = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
            where T6 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();
            ProtoPool<T6> pool6 = world.Pool<T6>();

            ref T1 component1 = ref pool1.Add(e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);
            ref T6 component6 = ref pool6.Add(e);

            onAddComponents?.Invoke(ref component1, ref component2, ref component3, ref component4, ref component5, ref component6);
        }

        public static void AddComponents<T1, T2, T3, T4, T5, T6, T7>(this ProtoWorld world, in ProtoEntity e, in EntityComponentsAccessDelegate<T1, T2, T3, T4, T5, T6, T7> onAddComponents = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
            where T6 : struct
            where T7 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();
            ProtoPool<T6> pool6 = world.Pool<T6>();
            ProtoPool<T7> pool7 = world.Pool<T7>();

            ref T1 component1 = ref pool1.Add(e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);
            ref T6 component6 = ref pool6.Add(e);
            ref T7 component7 = ref pool7.Add(e);

            onAddComponents?.Invoke(ref component1, ref component2, ref component3, ref component4, ref component5, ref component6, ref component7);
        }

        public static void AddComponents<T1, T2, T3, T4, T5, T6, T7, T8>(this ProtoWorld world, in ProtoEntity e, in EntityComponentsAccessDelegate<T1, T2, T3, T4, T5, T6, T7, T8> onAddComponents = null)
            where T1 : struct
            where T2 : struct
            where T3 : struct
            where T4 : struct
            where T5 : struct
            where T6 : struct
            where T7 : struct
            where T8 : struct
        {
            ProtoPool<T1> pool1 = world.Pool<T1>();
            ProtoPool<T2> pool2 = world.Pool<T2>();
            ProtoPool<T3> pool3 = world.Pool<T3>();
            ProtoPool<T4> pool4 = world.Pool<T4>();
            ProtoPool<T5> pool5 = world.Pool<T5>();
            ProtoPool<T6> pool6 = world.Pool<T6>();
            ProtoPool<T7> pool7 = world.Pool<T7>();
            ProtoPool<T8> pool8 = world.Pool<T8>();

            ref T1 component1 = ref pool1.Add(e);
            ref T2 component2 = ref pool2.Add(e);
            ref T3 component3 = ref pool3.Add(e);
            ref T4 component4 = ref pool4.Add(e);
            ref T5 component5 = ref pool5.Add(e);
            ref T6 component6 = ref pool6.Add(e);
            ref T7 component7 = ref pool7.Add(e);
            ref T8 component8 = ref pool8.Add(e);

            onAddComponents?.Invoke(ref component1, ref component2, ref component3, ref component4, ref component5, ref component6, ref component7, ref component8);
        }

        public static bool TryAdd<T>(this ProtoPool<T> pool, in ProtoEntity e, ref T component)
            where T : struct
        {
            if (pool.Has(e))
            {
                return false;
            }

            component = ref pool.Add(e);
            return true;
        }

        public static bool TryAdd<T>(this ProtoPool<T> pool, in ProtoEntity e)
            where T : struct
        {
            if (pool.Has(e))
            {
                return false;
            }

            pool.Add(e);
            return true;
        }

        public static bool TryGet<T>(this ProtoPool<T> pool, in ProtoEntity e, ref T component)
            where T : struct
        {
            if (!pool.Has(e))
            {
                return false;
            }

            component = ref pool.Get(e);
            return true;
        }

        public static bool TryDel<T>(this ProtoPool<T> pool, in ProtoEntity e)
            where T : struct
        {
            if (!pool.Has(e))
            {
                return false;
            }

            pool.Del(e);
            return true;
        }

        public static ref T GetOrAdd<T>(this ProtoPool<T> pool, in ProtoEntity e)
            where T : struct
        {
            if (pool.Has(e))
            {
                return ref pool.Get(e);
            }

            return ref pool.Add(e);
        }

        public static IteratorBuilder Iterator(this ProtoWorld world)
        {
            return new IteratorBuilder(world);
        }
    }
}