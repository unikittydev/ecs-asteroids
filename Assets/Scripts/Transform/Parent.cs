using Leopotam.EcsProto;

namespace Asteroids.Transform
{
    /// <summary>
    /// Родитель объекта, относительно которого нужно считать позицию и вращение.
    /// </summary>
    public struct Parent
    {
        public ProtoEntity Value;
    }
}