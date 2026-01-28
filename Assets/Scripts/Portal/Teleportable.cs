namespace Asteroids.Portal
{
    /// <summary>
    /// Телепортируемый объект. Чтобы он телепортировался на границе портала, его айди должен совпадать с айди портала!
    /// У игрока/пуль и астероидов раздельные порталы.
    /// </summary>
    public struct Teleportable
    {
        public int PortalId;
    }
}