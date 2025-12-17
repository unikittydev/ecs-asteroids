using Leopotam.EcsProto;

namespace Asteroids.Utils
{
    public delegate void EntityAccessDelegate<T1>(ProtoEntity e,
        ref T1 component1)
        where T1 : struct;

    public delegate void EntityAccessDelegate<T1, T2>(ProtoEntity e,
        ref T1 component1, ref T2 component2)
        where T1 : struct
        where T2 : struct;

    public delegate void EntityAccessDelegate<T1, T2, T3>(ProtoEntity e,
        ref T1 component1, ref T2 component2, ref T3 component3)
        where T1 : struct
        where T2 : struct
        where T3 : struct;

    public delegate void EntityAccessDelegate<T1, T2, T3, T4>(ProtoEntity e,
        ref T1 component1, ref T2 component2, ref T3 component3, ref T4 component4)
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct;

    public delegate void EntityAccessDelegate<T1, T2, T3, T4, T5>(ProtoEntity e,
        ref T1 component1, ref T2 component2, ref T3 component3, ref T4 component4,
        ref T5 component5)
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct;

    public delegate void EntityAccessDelegate<T1, T2, T3, T4, T5, T6>(ProtoEntity e,
        ref T1 component1, ref T2 component2, ref T3 component3, ref T4 component4,
        ref T5 component5, ref T6 component6)
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct;

    public delegate void EntityAccessDelegate<T1, T2, T3, T4, T5, T6, T7>(ProtoEntity e,
        ref T1 component1, ref T2 component2, ref T3 component3, ref T4 component4,
        ref T5 component5, ref T6 component6, ref T7 component7)
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct
        where T7 : struct;

    public delegate void EntityAccessDelegate<T1, T2, T3, T4, T5, T6, T7, T8>(ProtoEntity e,
        ref T1 component1, ref T2 component2, ref T3 component3, ref T4 component4,
        ref T5 component5, ref T6 component6, ref T7 component7, ref T8 component8)
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct
        where T7 : struct
        where T8 : struct;
}